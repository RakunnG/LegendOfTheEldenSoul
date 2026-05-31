using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    [Header("Referencias UI")]
    public Image staminaFillImage;

    [Header("Ajustes de Estamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float drainRate = 25f; // Cuánto gasta por segundo
    public float regenRate = 15f; // Cuánto recupera por segundo

    public bool isExhausted = false;

    void Start()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        // Detectar si el jugador quiere correr (ej. manteniendo Shift)
        bool isTryingToRun = Input.GetKey(KeyCode.LeftShift);

        if (isTryingToRun && !isExhausted)
        {
            // Consumir estamina
            currentStamina -= drainRate * Time.deltaTime;

            // Comprobar si se vació por completo
            if (currentStamina <= 0)
            {
                currentStamina = 0;
                isExhausted = true;
                staminaFillImage.color = Color.red; // Cambia a rojo al agotarse
            }
        }
        else
        {
            // Regenerar estamina
            currentStamina += regenRate * Time.deltaTime;

            // Comprobar si se llenó por completo
            if (currentStamina >= maxStamina)
            {
                currentStamina = maxStamina;
                
                if (isExhausted)
                {
                    isExhausted = false;
                    staminaFillImage.color = Color.green; // Vuelve a verde al recuperarse
                }
            }
        }

        // Actualizar la interfaz visual (Fill Amount va de 0 a 1)
        staminaFillImage.fillAmount = currentStamina / maxStamina;
    }
}