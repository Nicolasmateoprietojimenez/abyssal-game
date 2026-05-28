using Unity.Netcode;
using UnityEngine;

public class ItemPickup : NetworkBehaviour
{
    [SerializeField] public ItemData itemData;
    
    private float _actualPrice;
    private bool _isPickedUp = false;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            _actualPrice = itemData.GetRandomPrice();
    }

    public float GetPrice() => _actualPrice;

    public bool TryPickup()
    {
        if (_isPickedUp) return false;
        _isPickedUp = true;
        return true;
    }
}