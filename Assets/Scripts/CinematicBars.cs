using UnityEngine;

public class CinematicBars : MonoBehaviour
{
    [Header("Referencias UI")]
    public RectTransform topBar;
    public RectTransform bottomBar;

    [Header("Configuración")]
    public float barHeight = 150f; // El grosor de tus barras
    public float speed = 5f;       // Velocidad del deslizamiento

    private bool isVisible = false;

    void Update()
    {
        // Calculamos la posición objetivo (Y) para cada barra
        // Si es visible, la posición es 0 (dentro de la pantalla). Si no, es la altura (fuera).
        float topTargetY = isVisible ? 0 : barHeight;
        float bottomTargetY = isVisible ? 0 : -barHeight;

        // Suavizamos el movimiento con Lerp
        Vector2 topPos = topBar.anchoredPosition;
        topPos.y = Mathf.Lerp(topPos.y, topTargetY, Time.deltaTime * speed);
        topBar.anchoredPosition = topPos;

        Vector2 bottomPos = bottomBar.anchoredPosition;
        bottomPos.y = Mathf.Lerp(bottomPos.y, bottomTargetY, Time.deltaTime * speed);
        bottomBar.anchoredPosition = bottomPos;
    }

    // Esta función la llamaremos desde la cámara
    public void ToggleBars(bool show)
    {
        isVisible = show;
    }
}