using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Asignaciones")]
    public Transform target; 
    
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
    
    [Tooltip("Desplazamiento lateral (X) y vertical (Y) al apuntar")]
    public Vector2 lockOnOffset = new Vector2(1.5f, -0.5f); 
    [Tooltip("Qué tan cerca se pone la cámara en modo combate")]
    public float lockOnDistance = 6.0f;

    [Header("UI Cinemática")]
    public CinematicBars cinematicBarsUI; 
    
    // Variables internas de control
    private float currentDistance;
    private Vector2 currentOffset;
    [HideInInspector] public Transform lockedEnemy; 
    [HideInInspector] public bool isTargetingMode = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        currentDistance = defaultDistance; 
        lockedEnemy = null; 
    }

    void LateUpdate()
    {
        if (target == null) return;

        // --- LÓGICA HÍBRIDA DE Z-TARGETING ---
        
        // 1. Cuando PRESIONAS el botón hacia abajo
        if (Input.GetKeyDown(centerCameraKey)) 
        {
            if (lockedEnemy != null)
            {
                // Si ya teníamos un enemigo, lo soltamos (Toggle OFF)
                lockedEnemy = null;
                isTargetingMode = false;
                if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(false);
            }
            else
            {
                // Si no teníamos enemigo, buscamos uno
                Collider[] nearbyEnemies = Physics.OverlapSphere(target.position, lockOnRadius, enemyLayer);
                
                if (nearbyEnemies.Length > 0)
                {
                    // ¡Encontramos uno! Lo fijamos permanentemente hasta volver a presionar (Toggle ON)
                    lockedEnemy = nearbyEnemies[0].transform;
                    isTargetingMode = true;
                    if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(true);
                }
                else
                {
                    // No hay enemigos. Entramos en modo "Mirar" temporal (Hold)
                    isTargetingMode = true;
                    if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(true);
                    
                    // Centramos la cámara a la espalda
                    yaw = target.eulerAngles.y;
                    pitch = 10f;
                }
            }
        }

        // 2. Cuando SUELTAS el botón
        if (Input.GetKeyUp(centerCameraKey))
        {
            // Si soltamos el botón y NO hay un enemigo fijado, apagamos el modo temporal
            if (lockedEnemy == null && isTargetingMode)
            {
                isTargetingMode = false;
                if (cinematicBarsUI != null) cinematicBarsUI.ToggleBars(false);
            }
            // Si hay un enemigo fijado, no hacemos nada (se queda fijado)
        }

        // -------------------------------------

        // 3. Control de rotación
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

        // 4. Zoom y Desplazamiento
        float targetCamDistance = isTargetingMode ? lockOnDistance : defaultDistance;
        Vector2 targetCamOffset = lockedEnemy != null ? lockOnOffset : Vector2.zero; 

        currentDistance = Mathf.Lerp(currentDistance, targetCamDistance, Time.deltaTime * 5f);
        currentOffset = Vector2.Lerp(currentOffset, targetCamOffset, Time.deltaTime * 5f);

        Vector3 targetPosition = target.position + Vector3.up * heightOffset;
        targetPosition += transform.right * currentOffset.x;
        targetPosition += transform.up * currentOffset.y;

        Vector3 desiredPosition = targetPosition - transform.forward * currentDistance;

        // 5. Colisiones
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

    private void OnDrawGizmosSelected()
    {
        if (target != null)
        {
            Gizmos.color = new Color(1, 0, 0, 0.3f);
            Gizmos.DrawWireSphere(target.position, lockOnRadius);
        }
    }
}