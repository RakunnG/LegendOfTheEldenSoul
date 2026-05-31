using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [Header("Settings")]
    public GameObject inventoryPanel;
    public KeyCode toggleKey = KeyCode.I;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            bool isActive = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(isActive);

            if (isActive)
            {
                // Mostramos el cursor para interactuar con el inventario
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                // Volvemos a bloquear el cursor para el juego normal
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
