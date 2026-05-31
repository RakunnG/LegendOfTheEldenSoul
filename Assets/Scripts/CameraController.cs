using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Asignaciones Básicas")]
    public Transform target; 
    
    [Header("Conexión con el Inventario")]
    [Tooltip("El script del jugador que sabe qué arma tenemos")]
    public EquipManager equipManager; 

    [Header("Configuración de Posición")]
    public float defaultDistance = 10.0f; 
    public float heightOffset = 3.0f; 

    [Header("Sensibilidad y Límites")]
    public float rotationSpeed = 3.0f;
    public float minPitch = -20.0f; 
    public float maxPitch = 70.0f;  

    [Header("Suavizado")]
    public float smoothTime = 0.12f;
    private Vector3 currentRotation;
    private Vector3 smoothVelocity = Vector3.zero;
    private float yaw;
    private float pitch;

    [Header("Colisiones")]
    public LayerMask collisionLayers;
    public float cameraRadius = 0.3f; 

    [Header("Z-Targeting (Fijar Enemigo)")]
    public KeyCode centerCameraKey = KeyCode.Z;
    public LayerMask enemyLayer; 
    public float lockOnRadius = 15f; 
    public Vector2 lockOnOffset = new Vector2(1.5f, -0.5f); 
    public float lockOnDistance = 6.0f;

    [Header("UI Cinemática")]
    public CinematicBars cinematicBarsUI; 

    [Header("Arco (Primera Persona)")]
    public KeyCode aimKey = KeyCode.Mouse1; 
    public Camera camaraTerceraPersona;     
    public Camera camaraApuntado;           
    
    [Header("Modelos y Visibilidad")]
    [Tooltip("Arrastra aquí el arco rojo de primera persona (desde la jerarquía)")]
    public GameObject arcoPrimeraPersona;   
    public GameObject[] partesCuerpoFijasOcultar; 

    [HideInInspector] public GameObject equippedSword; 
    [HideInInspector] public GameObject equippedShield; 

    private float currentDistance;
    private Vector2 currentOffset;
    [HideInInspector] public Transform lockedEnemy; 
    [HideInInspector] public bool isTargetingMode = false;
    [HideInInspector] public bool estaApuntando = false; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        currentDistance = defaultDistance; 
        lockedEnemy = null; 

        if (camaraTerceraPersona == null) camaraTerceraPersona = GetComponent<Camera>();
        if (camaraApuntado == null && target != null) camaraApuntado = target.GetComponentInChildren<Camera>();
        
        // Autoconectar con el EquipManager del jugador
        if (equipManager == null && target != null) equipManager = target.GetComponent<EquipManager>();

        if (camaraTerceraPersona != null) camaraTerceraPersona.enabled = true;
        if (camaraApuntado != null) camaraApuntado.enabled = false;
        if (arcoPrimeraPersona != null) arcoPrimeraPersona.SetActive(false);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // --- 1. LÓGICA DE INPUTS (CON REVISIÓN DE INVENTARIO) ---

        // Preguntamos si el jugador tiene el arco equipado
        bool tieneArcoEquipado = equipManager != null && equipManager.currentWeapon == WeaponType.Bow;

        // SOLO permitimos usar el input de apuntar si tiene el arco
        if (tieneArcoEquipado)
        {
            if (Input.GetKeyDown(aimKey)) CambiarEstadoArco(true);
            else if (Input.GetKeyUp(aimKey)) CambiarEstadoArco(false);
        }
        else
        {
            // Si el jugador cambió de arma mientras apuntaba, lo sacamos de la 1ra persona a la fuerza
            if (estaApuntando) CambiarEstadoArco(false);
        }

        // El Z-Targeting solo funciona si NO estamos apuntando
        if (!estaApuntando)
        {
            HandleZTargetingInput();
        }

        // --- 2. LÓGICA DE CÁMARAS ---
        if (estaApuntando)
        {
            HandleFirstPersonAiming();
            return; 
        }

        HandleThirdPersonCamera();
    }

    private void HandleZTargetingInput()
    {
        if (Input.GetKeyDown(centerCameraKey)) 
        {
            if (lockedEnemy != null)
            {
                lockedEnemy = null;
                isTargetingMode = false;
                if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(false);
            }
            else
            {
                Collider[] nearbyEnemies = Physics.OverlapSphere(target.position, lockOnRadius, enemyLayer);
                
                if (nearbyEnemies.Length > 0)
                {
                    lockedEnemy = nearbyEnemies[0].transform;
                    isTargetingMode = true;
                    if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(true);
                }
                else
                {
                    isTargetingMode = true;
                    if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(true);
                    yaw = target.eulerAngles.y;
                    pitch = 10f;
                }
            }
        }

        if (Input.GetKeyUp(centerCameraKey))
        {
            if (lockedEnemy == null && isTargetingMode)
            {
                isTargetingMode = false;
                if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(false);
            }
        }
    }

    private void HandleFirstPersonAiming()
    {
        yaw += Input.GetAxis("Mouse X") * rotationSpeed;
        pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        target.rotation = Quaternion.Euler(0, yaw, 0);

        if (camaraApuntado != null)
        {
            camaraApuntado.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }
    }

    private void HandleThirdPersonCamera()
    {
        if (lockedEnemy != null)
        {
            Vector3 directionToEnemy = lockedEnemy.position - target.position;
            directionToEnemy.y = 0; 
            
            if (directionToEnemy != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy);
                yaw = Mathf.LerpAngle(yaw, targetRotation.eulerAngles.y, Time.deltaTime * 10f);
                pitch = Mathf.Lerp(pitch, 10f, Time.deltaTime * 10f); 
            }
        }
        else if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        currentRotation = Vector3.SmoothDamp(currentRotation, new Vector3(pitch, yaw), ref smoothVelocity, smoothTime);
        transform.eulerAngles = currentRotation;

        float targetCamDistance = isTargetingMode ? lockOnDistance : defaultDistance;
        Vector2 targetCamOffset = lockedEnemy != null ? lockOnOffset : Vector2.zero; 

        currentDistance = Mathf.Lerp(currentDistance, targetCamDistance, Time.deltaTime * 5f);
        currentOffset = Vector2.Lerp(currentOffset, targetCamOffset, Time.deltaTime * 5f);

        Vector3 targetPosition = target.position + Vector3.up * heightOffset;
        targetPosition += transform.right * currentOffset.x;
        targetPosition += transform.up * currentOffset.y;

        Vector3 desiredPosition = targetPosition - transform.forward * currentDistance;

        Vector3 direction = desiredPosition - targetPosition;
        if (Physics.SphereCast(targetPosition, cameraRadius, direction.normalized, out RaycastHit hit, currentDistance, collisionLayers))
        {
            transform.position = targetPosition + direction.normalized * (hit.distance - 0.1f);
        }
        else
        {
            transform.position = desiredPosition;
        }
    }

    private void CambiarEstadoArco(bool apuntando)
    {
        estaApuntando = apuntando;

        if (camaraTerceraPersona != null) camaraTerceraPersona.enabled = !apuntando;
        if (camaraApuntado != null) camaraApuntado.enabled = apuntando;

        // AQUÍ ES DONDE SE ENCIENDE EL ARCO DE 1RA PERSONA
        if (arcoPrimeraPersona != null) arcoPrimeraPersona.SetActive(apuntando);

        foreach (GameObject parte in partesCuerpoFijasOcultar)
        {
            ToggleRenderer(parte, !apuntando);
        }

        ToggleRenderer(equippedSword, !apuntando);
        ToggleRenderer(equippedShield, !apuntando);

        if (apuntando)
        {
            lockedEnemy = null;
            isTargetingMode = false;
            if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(true);
        }
        else
        {
            if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(false);
        }
    }

    private void ToggleRenderer(GameObject go, bool enabled)
    {
        if (go != null)
        {
            Renderer renderizador = go.GetComponent<Renderer>();
            if (renderizador != null) renderizador.enabled = enabled;
        }
    }
}