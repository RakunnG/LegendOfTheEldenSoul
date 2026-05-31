using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Stats")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.5f; 
    public float groundDrag = 5f;
    public float gravity = -9.81f;

    [Header("Dodge Settings")]
    public float dodgeForce = 15f;       
    public float dodgeVerticalForce = 4f;
    public float dodgeDuration = 0.35f;  

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    
    // Referencia opcional al controlador de estamina
    private StaminaController stamina;

    // --- NUEVO: REFERENCIA AL ANIMATOR ---
    private Animator anim;

    // Variables de Estado para el Esquive
    private bool isDodging = false;
    private float dodgeTimer = 0f;
    private Vector3 dodgeVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        stamina = GetComponent<StaminaController>();
        
        // --- NUEVO: BUSCAR EL ANIMATOR AL INICIAR ---
        // Usamos GetComponentInChildren porque el Animator está en el modelo 3D (hijo), no en el Empty
        anim = GetComponentInChildren<Animator>(); 
    }

    void Update()
    {
        if (isDodging)
        {
            HandleDodgeMovement();
        }
        else
        {
            HandleMovement();
            HandleDodgeInput();
            
            if (!isDodging)
            {
                HandleGravityAndMove();
            }
        }
    }

    void HandleMovement()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredDir = forward * verticalInput + right * horizontalInput;

        if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

        // --- NUEVO: ENVIAR LA VELOCIDAD AL ANIMATOR ---
        if (anim != null)
        {
            // desiredDir.magnitude es 0 cuando estás quieto y 1 cuando te mueves.
            // Esto activará la condición "Velocidad > 0.1" que pusiste en Unity.
            anim.SetFloat("Velocidad", desiredDir.magnitude);
        }
        // ----------------------------------------------

        CameraController camController = Camera.main.GetComponent<CameraController>();
        bool isTargeting = camController != null && camController.lockedEnemy != null;

        // MODO COMBATE: El personaje se mueve lateralmente pero siempre mira al enemigo
        if (isTargeting)
        {
            Vector3 lookAtEnemyDir = camController.lockedEnemy.position - transform.position;
            lookAtEnemyDir.y = 0; 
            
            if (lookAtEnemyDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookAtEnemyDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 15f);
            }
        }
        // MODO EXPLORACIÓN: Rotación normal hacia la dirección de movimiento
        else if (desiredDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(desiredDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }

        float currentSpeed = moveSpeed;

        bool isTryingToRun = Input.GetKey(KeyCode.LeftShift) && desiredDir.sqrMagnitude > 0;
        bool canRun = stamina == null || !stamina.isExhausted;

        if (isTryingToRun && canRun)
        {
            currentSpeed *= sprintMultiplier;
        }

        moveDirection.x = desiredDir.x * currentSpeed;
        moveDirection.z = desiredDir.z * currentSpeed;
    }

    void HandleGravityAndMove()
    {
        if (controller.isGrounded)
        {
            moveDirection.y = -1f;
        }
        else
        {
            moveDirection.y += gravity * Time.deltaTime;
        }

        controller.Move(moveDirection * Time.deltaTime);
    }

    void HandleDodgeInput()
    {
        CameraController camController = Camera.main.GetComponent<CameraController>();
        bool isTargeting = camController != null && camController.lockedEnemy != null;
        
        if (isTargeting && Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            float verticalInput = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(horizontalInput) > 0 || verticalInput < 0)
            {
                StartDodge(horizontalInput, verticalInput);
            }
        }
    }

    void StartDodge(float h, float v)
    {
        isDodging = true;
        dodgeTimer = dodgeDuration;

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 dir = Vector3.zero;

        if (v < 0) dir = -forward; 
        else if (h > 0) dir = right; 
        else if (h < 0) dir = -right; 

        dodgeVelocity = dir * dodgeForce;
        moveDirection.y = dodgeVerticalForce; 
    }

    void HandleDodgeMovement()
    {
        dodgeTimer -= Time.deltaTime;
        moveDirection.y += gravity * Time.deltaTime;

        Vector3 currentDodgeMove = dodgeVelocity;
        currentDodgeMove.y = moveDirection.y;

        controller.Move(currentDodgeMove * Time.deltaTime);

        if (dodgeTimer <= 0 && controller.isGrounded)
        {
            isDodging = false;
        }
    }
}