using UnityEngine;
using UnityEngine.UI; // ¡SÚPER IMPORTANTE! Esto nos permite controlar las imágenes de la UI

public class InventoryToggle : MonoBehaviour
{
    [Header("Configuración de UI")]
    public GameObject inventoryPanel;
    public KeyCode toggleKey = KeyCode.Tab; 

    [Header("Estado del Inventario (¿El jugador tiene el arma?)")]
    [Tooltip("Marca esta casilla si el jugador ya consiguió la espada")]
    public bool tieneEspada = true; 
    [Tooltip("Marca esta casilla si el jugador ya consiguió el arco")]
    public bool tieneArco = true;

    [Header("Iconos de la carpeta Proyecto (Sprites)")]
    public Sprite iconoEspada;
    public Sprite iconoArco;

    [Header("Referencias de los Iconos en la Jerarquía (UI Images)")]
    public Image imagenSlotEspada; 
    public Image imagenSlotArco;   

    [Header("Referencias Internas")]
    public EquipManager equipManager; 

    void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (equipManager == null)
        {
            equipManager = GetComponent<EquipManager>();
        }

        // Dibujamos los iconos correspondientes al iniciar la partida
        ActualizarIconosUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("🚨 ERROR: No has asignado el 'Inventory Panel'.");
            return; 
        }

        bool shouldBeActive = !inventoryPanel.activeSelf;
        inventoryPanel.SetActive(shouldBeActive);

        if (shouldBeActive)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            // Cada vez que abrimos el inventario, actualizamos los iconos 
            // por si el jugador recogió un arma nueva mientras jugaba
            ActualizarIconosUI();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // ESTA FUNCIÓN SE ENCARGA DE HACER APARECER O DESAPARECER LOS ICONOS
    public void ActualizarIconosUI()
    {
        // --- CONTROL VISUAL DE LA ESPADA ---
        if (imagenSlotEspada != null)
        {
            if (tieneEspada && iconoEspada != null)
            {
                imagenSlotEspada.sprite = iconoEspada; // Ponemos el dibujo de la espada
                imagenSlotEspada.enabled = true;       // Hacemos visible el icono
            }
            else
            {
                imagenSlotEspada.enabled = false;      // Ocultamos el icono si no la tiene
            }
        }

        // --- CONTROL VISUAL DEL ARCO ---
        if (imagenSlotArco != null)
        {
            if (tieneArco && iconoArco != null)
            {
                imagenSlotArco.sprite = iconoArco;     // Ponemos el dibujo del arco
                imagenSlotArco.enabled = true;         // Hacemos visible el icono
            }
            else
            {
                imagenSlotArco.enabled = false;        // Ocultamos el icono si no la tiene
            }
        }
    }

    public void EquipSword()
    {
        // Solo permitimos equiparla si la casilla 'tieneEspada' está marcada
        if (tieneEspada && equipManager != null)
        {
            equipManager.Equip(WeaponType.Sword); 
            ToggleInventory(); 
        }
    }

    public void EquipBow()
    {
        // Solo permitimos equiparlo si la casilla 'tieneArco' está marcada
        if (tieneArco && equipManager != null)
        {
            equipManager.Equip(WeaponType.Bow); 
            ToggleInventory(); 
        }
    }
}