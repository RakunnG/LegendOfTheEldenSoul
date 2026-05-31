using UnityEngine;

public class BowShooter : MonoBehaviour
{
    [Header("Referencias")]
    public CameraController cameraController; // Para saber si estamos apuntando
    public GameObject arrowPrefab;            // Tu archivo de la flecha
    public Transform shootPoint;              // El lugar desde donde sale

    [Header("Configuración de Disparo")]
    public float shootForce = 40f;            // Qué tan rápido sale la flecha
    public float fireRate = 0.5f;             // Tiempo entre disparos
    private float nextFireTime = 0f;

    void Start()
    {
        // Autoconectar con la cámara si se te olvida
        if (cameraController == null && Camera.main != null)
        {
            cameraController = Camera.main.GetComponent<CameraController>();
        }
    }

    void Update()
    {
        // Solo permitimos disparar si la cámara confirma que estamos apuntando en 1ra persona
        if (cameraController != null && cameraController.estaApuntando)
        {
            // Clic izquierdo (Fire1) para disparar
            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                Disparar();
                nextFireTime = Time.time + fireRate; // Reiniciamos el temporizador
            }
        }
    }

    void Disparar()
    {
        if (arrowPrefab == null || shootPoint == null) return;

        // 1. Instanciar (Clonar) la flecha en la posición y rotación del Punto_Disparo
        GameObject flecha = Instantiate(arrowPrefab, shootPoint.position, shootPoint.rotation);

        // 2. Obtener la física de la flecha recién creada
        Rigidbody rb = flecha.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            // 3. Aplicar una fuerza tremenda hacia adelante (shootPoint.forward)
            rb.linearVelocity = shootPoint.forward * shootForce;
        }
    }
}