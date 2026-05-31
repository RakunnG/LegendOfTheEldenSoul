using UnityEngine;

public class Arrow : MonoBehaviour
{
    [Header("Configuración de Desaparición")]
    [Tooltip("Tiempo en segundos que la flecha se queda clavada antes de borrarse sola. Pon 0 si quieres que desaparezca al instante.")]
    public float tiempoParaDesaparecer = 5f;

    private Rigidbody rb;
    private bool isStuck = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // OPCIONAL: Si el jugador dispara una flecha al cielo y nunca choca con nada, 
        // la borramos automáticamente después de 15 segundos para no perder rendimiento.
        Destroy(gameObject, 15f);
    }

    void Update()
    {
        // Si la flecha está volando, hace que la punta mire hacia la dirección en la que cae
        if (!isStuck && rb.linearVelocity != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si ya se clavó, ignoramos futuros choques
        if (isStuck) return;

        isStuck = true;
        
        // Detenemos las físicas para que se quede quieta
        rb.isKinematic = true; 
        
        // Apagamos su colisionador para que no estorbe
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // Hacemos que la flecha sea hija del objeto que golpeó
        transform.SetParent(collision.transform); 

        // --- LA MAGIA ESTÁ AQUÍ ---
        // Le decimos a Unity que destruya este GameObject completo.
        // Al pasarle 'tiempoParaDesaparecer', el motor esperará esos segundos antes de borrarlo.
        Destroy(gameObject, tiempoParaDesaparecer);
    }
}