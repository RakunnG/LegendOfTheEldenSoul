using UnityEngine;

// Define los tipos de armas disponibles en tu juego de manera global
public enum WeaponType { None, Sword, Bow }

public class EquipManager : MonoBehaviour
{
    [Header("Estado Actual")]
    public WeaponType currentWeapon = WeaponType.None;

    [Header("Prefabs de las Armas (Desde la carpeta Proyecto)")]
    public GameObject swordPrefab;
    public GameObject bowThirdPersonPrefab; // Opcional (por si tienes un modelo de arco para la mano en 3ra persona)

    [Header("Sockets (Objetos vacíos en la jerarquía)")]
    public Transform handSocket; // Arrastra aquí tu 'WeaponSocket_Hand'

    [Header("Referencias de 1ra Persona")]
    public GameObject bowViewModelInHead; // Tu prisma rojo inclinado que está dentro de la cabeza

    // Variables internas de control
    private GameObject currentWeaponInstance; // Guarda el clon del arma que está actualmente en la mano
    private CameraController camController;

    void Start()
    {
        // Buscamos el script CameraController en la cámara principal
        if (Camera.main != null)
        {
            camController = Camera.main.GetComponent<CameraController>();
        }
        
        // Al iniciar la partida, equipamos la espada por defecto automáticamente
        Equip(WeaponType.Sword); 
    }

    // ESTE MÉTODO ES EL NÚCLEO: Se encarga de cambiar de arma físicamente
    public void Equip(WeaponType weaponToEquip)
    {
        currentWeapon = weaponToEquip;

        // 1. Destruir el arma anterior si ya había una clonada en la mano
        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
        }

        // 2. Instanciar (crear el clon físico) del nuevo Prefab dentro del Socket de la mano
        if (currentWeapon == WeaponType.Sword && swordPrefab != null)
        {
            currentWeaponInstance = Instantiate(swordPrefab, handSocket);
        }
        else if (currentWeapon == WeaponType.Bow && bowThirdPersonPrefab != null)
        {
            currentWeaponInstance = Instantiate(bowThirdPersonPrefab, handSocket);
        }

        // 3. Resetear posición y rotación local (Crucial para que el clon se alinee exactamente donde pusiste el Socket)
        if (currentWeaponInstance != null)
        {
            currentWeaponInstance.transform.localPosition = Vector3.zero;
            currentWeaponInstance.transform.localRotation = Quaternion.identity;
        }

        // 4. Controlar la visibilidad lógica del arco de Primera Persona (El prisma de la cabeza)
        if (bowViewModelInHead != null)
        {
            // El prisma de la cabeza solo se activa lógicamente si el jugador tiene el arco equipado como arma actual
            bowViewModelInHead.SetActive(false);
        }

        // 5. Informar dinámicamente a la cámara qué objeto físico está en la mano para que pueda ocultarlo al apuntar
        ActualizarReferenciasDeCamara();
    }

    void ActualizarReferenciasDeCamara()
    {
        if (camController == null) return;

        // Le pasamos el clon del arma actual a la variable de la cámara.
        // Si es la espada, la cámara la apagará al entrar en primera persona para evitar clipping.
        camController.equippedSword = currentWeaponInstance;
    }
}