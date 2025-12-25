using UnityEngine;

[CreateAssetMenu(fileName = "NewConsumable", menuName = "Market/Consumable Item")]
public class ConsumableItemSO : ScriptableObject
{
    [Header("Thông tin hiển thị")]
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;

    [Header("Giá")]
    public float price;

    [Header("Chỉ số hồi phục")]
    public float hpAmount;
    public float hungerAmount;
}