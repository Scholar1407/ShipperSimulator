using UnityEngine;

// Cho phép tạo đối tượng OrderData từ Unity Editor
[CreateAssetMenu(fileName = "NewOrder", menuName = "Shipper/Order Data")]
public class OrderData : ScriptableObject
{
    public string customerName = "NPC Customer";
    public string itemDescription = "Fast Food";
    
    [Header("Delivery Locations")]
    // (Tọa độ sẽ được xác định trong Unity Editor)
    public Vector3 pickupLocation; 
    public Vector3 dropoffLocation;

    [Header("Time & Money")]
    public float basePayment = 9000f; // Tiền cơ bản
    public float baseTimeLimit = 300f; // Giới hạn thời gian (giây game)
    public float distance; // Khoảng cách (tính toán sau)
}