using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Estadísticas de Salud")]
    public float maxHealth = 100f;  // Ahora es float
    public float currentHealth;     // Ahora es float

    [Header("Estados")]
    public bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Ahora acepta daño con decimales (ej: 12.5f)
    public void TakeDamage(float damageAmount) 
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log("¡Link recibió daño! Vida actual: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        if (isDead) return;

        currentHealth += healAmount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        Debug.Log("¡Jugador curado! Vida actual: " + currentHealth);
    }

    void Die()
    {
        isDead = true;
        Debug.Log("¡GAME OVER! El jugador ha muerto.");

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
        {
            movement.enabled = false;
        }
    }

    // PRUEBAS DE DAÑO

    void Update()
    {
        // Daño de medio corazón (12.5)
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(12.5f); 
        }

        // Daño de un corazón entero (25)
        if (Input.GetKeyDown(KeyCode.L))
        {
            TakeDamage(25f); 
        }

        //daño de un cuarto de corazon (6.25)
        if (Input.GetKeyDown(KeyCode.J))
        {
            TakeDamage(6.25f);
        }
    }
}