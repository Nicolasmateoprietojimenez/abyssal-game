using UnityEngine;

public enum ItemType { Collectible, Usable, Heavy }

[CreateAssetMenu(fileName = "NewItem", menuName = "SpacePirates/Item")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;

    [Header("Stats")]
    public ItemType itemType;
    public float weight;
    public float basePrice;
    public float priceVariance = 0.3f; // variacion aleatoria del precio (30%)

    [Header("Heavy Object")]
    public bool isTwoHanded;        // bloquea el inventario
    public float heavySpeedMultiplier = 0.4f; // velocidad al cargarlo

    public float GetRandomPrice()
    {
        float variance = basePrice * priceVariance;
        return Mathf.Round(basePrice + Random.Range(-variance, variance));
    }
}