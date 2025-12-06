using UnityEngine;

[CreateAssetMenu(fileName = "NewFood", menuName = "Shipper/Food Data")]
public class FoodData : ScriptableObject
{
    public string foodName;
    public Sprite foodIcon;
    public float cost;        // Giá tiền

    [Header("Chỉ số phục hồi")]
    public float hungerRecover;  // Hồi độ đói
    public float healthyRecover; // Hồi chỉ số Healthy (StatSystem có chỉ số này)
}