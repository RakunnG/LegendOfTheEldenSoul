using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthUI : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerHealth playerHealth; // Referencia al script de salud
    public List<Image> heartImages;   // Lista de los objetos de imagen de los corazones

    void Update()
    {
        UpdateHearts();
    }

    void UpdateHearts()
    {
        // Dividimos por 25 porque cada corazón representa 25 puntos de vida
        // Usamos un 'float' para capturar los decimales y tener vaciado parcial
        float heartsFullCount = (float)playerHealth.currentHealth / 25f;

        for (int i = 0; i < heartImages.Count; i++)
        {
            if (i < Mathf.FloorToInt(heartsFullCount))
            {
                // Este corazón está completamente lleno
                heartImages[i].fillAmount = 1f;
            }
            else if (i == Mathf.FloorToInt(heartsFullCount))
            {
                // Este es el corazón que se está vaciando
                // heartsFullCount - i nos da el decimal restante (ej: 3.5 - 3 = 0.5)
                heartImages[i].fillAmount = heartsFullCount - i;
            }
            else
            {
                // Este corazón está completamente vacío
                heartImages[i].fillAmount = 0f;
            }
        }
    }
}