using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Stats")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.5f; 
    [Tooltip("Velocidad al caminar mientras apuntas")]
    public float aimMovementSpeed = 2f; 
    public float groundDrag = 5f;
    public float gravity = -9.81f;

    [Header("Dodge Settings")]
    public float dodgeForce = 15f;       
    public float dodgeVerticalForce = 4f;
    public float dodgeDuration = 0.35f;  

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    
    private StaminaController stamina;
    private Animator anim;
    
    // Nueva Referencia para saber si estamos apuntando
    private CameraController camController; 

    private bool isDodging = false;
    private float dodgeTimer = 0f;
    private Vector3 dodgeVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        stamina = GetComponent<StaminaController>();
        anim = GetComponentInChildren<Animator>(); 
        
        // Buscamos el controlador de cámara, asumiendo que está en la Main Camera inicial
        if (Camera.main != null)
        {
            camController = Camera.main.GetComponent<CameraController>();
        }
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

        // --- CORRECCIÓN DEL ERROR DE CAMERA.MAIN ---
        // Buscamos la cámara que esté renderizando (así funciona tanto en 1ra como en 3ra persona)
        Camera activeCam = Camera.main; 
        
        // Si no hay MainCamera activa, buscamos la cámara de apuntado
        if (activeCam == null && camController != null) 
        {
            activeCam = camController.camaraApuntado;
        }

        // Si por alguna razón ninguna cámara es encontrada, no procesamos movimiento
        if (activeCam == null) return; 
        
        Vector3 forward = activeCam.transform.forward;
        Vector3 right = activeCam.transform.right;

        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredDir = forward * verticalInput + right * horizontalInput;

        if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

        if (anim != null)
        {
            anim.SetFloat("Velocidad", desiredDir.magnitude);
        }

        bool isTargeting = camController != null && camController.lockedEnemy != null;
        bool isAimingWithBow = camController != null && camController.estaApuntando;

        // MODO APUNTANDO (1ra Persona): Movimiento lento (strafing)
        if (isAimingWithBow)
        {
            // No forzamos la rotación del modelo aquí, porque el CameraController ya lo está
            // rotando en base al ratón de izquierda a derecha. Solo calculamos la dirección.
        }
        // MODO COMBATE (3ra Persona Z-Targeting): Moverse mirando al enemigo
        else if (isTargeting)
        {
            Vector3 lookAtEnemyDir = camController.lockedEnemy.position - transform.position;
            lookAtEnemyDir.y = 0; 
            
            if (lookAtEnemyDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookAtEnemyDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 15f);
            }
        }
        // MODO EXPLORACIÓN (3ra Persona Normal): Rotación hacia la dirección
        else if (desiredDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(desiredDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }

        // --- GESTIÓN DE VELOCIDAD SEGÚN EL MODO ---
        float currentSpeed = moveSpeed;

        if (isAimingWithBow)
        {
            // Prioridad máxima: si estás apuntando el arco, no puedes correr y vas lento
            currentSpeed = aimMovementSpeed;
        }
        else
        {
            bool isTryingToRun = Input.GetKey(KeyCode.LeftShift) && desiredDir.sqrMagnitude > 0;
            bool canRun = stamina == null || !stamina.isExhausted;

            if (isTryingToRun && canRun)
            {
                currentSpeed *= sprintMultiplier;
            }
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
        // El esquive solo está permitido si estás haciendo Z-Targeting (no con el arco)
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