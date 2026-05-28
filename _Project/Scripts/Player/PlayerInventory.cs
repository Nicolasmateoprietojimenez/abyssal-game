using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerInventory : NetworkBehaviour
{
    [Header("Capacidad")]
    [SerializeField] public float maxWeight = 50f;

    [Header("Referencias")]
    [SerializeField] private PlayerController playerController;

    // Items en inventario
    public List<ItemData> items = new List<ItemData>();
    public float currentWeight = 0f;

    // Item de dos manos
    public ItemData twoHandedItem = null;
    public bool HasTwoHandedItem => twoHandedItem != null;

    // Evento para actualizar UI
    public System.Action OnInventoryChanged;

    private PlayerInputActions _input;

    private void Awake()
    {
        _input = new PlayerInputActions();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        _input.Player.Enable();
        _input.Player.Interact.performed += ctx => TryPickupNearby();
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        _input.Player.Disable();
    }

    private void TryPickupNearby()
    {
        // Buscar item cercano con raycast
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        if (Physics.Raycast(ray, out RaycastHit hit, 2.5f))
        {
            ItemPickup pickup = hit.collider.GetComponent<ItemPickup>();
            if (pickup != null)
                TryAddItem(pickup);
        }
    }

    public bool TryAddItem(ItemPickup pickup)
    {
        ItemData data = pickup.itemData;

        // Si es de dos manos
        if (data.isTwoHanded)
        {
            if (HasTwoHandedItem) return false; // ya tenemos uno
            twoHandedItem = data;
            pickup.gameObject.SetActive(false);
            UpdateSpeedMultiplier();
            OnInventoryChanged?.Invoke();
            return true;
        }

        // Si tenemos item de dos manos bloqueamos inventario
        if (HasTwoHandedItem) return false;

        // Verificar peso
        if (currentWeight + data.weight > maxWeight) return false;

        items.Add(data);
        currentWeight += data.weight;
        pickup.gameObject.SetActive(false);
        UpdateSpeedMultiplier();
        OnInventoryChanged?.Invoke();
        return true;
    }

    public void DropTwoHandedItem()
    {
        if (!HasTwoHandedItem) return;
        twoHandedItem = null;
        UpdateSpeedMultiplier();
        OnInventoryChanged?.Invoke();
    }

    private void UpdateSpeedMultiplier()
    {
        if (playerController == null) return;

        if (HasTwoHandedItem)
        {
            playerController.SetSpeedMultiplier(twoHandedItem.heavySpeedMultiplier);
            return;
        }

        // Escalar velocidad segun peso (0 peso = 1.0, maximo peso = 0.5)
        float weightRatio = currentWeight / maxWeight;
        float multiplier = Mathf.Lerp(1f, 0.5f, weightRatio);
        playerController.SetSpeedMultiplier(multiplier);
    }
}