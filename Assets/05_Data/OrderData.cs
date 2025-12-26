using UnityEngine;

// Cho phép tạo đối tượng OrderData từ Unity Editor
[CreateAssetMenu(fileName = "NewOrder", menuName = "Shipper/Order Data")]
public class OrderData : ScriptableObject
{
    [Header("Thông tin hiển thị")]
    public string customerName = "Khách Hàng";
    public string itemDescription = "Kiện hàng";    
    public Sprite itemIcon;
    

    [Header("Cấu hình Giá & Thời gian")]
    public float basePayment = 3000f; 
    public float baseTimeLimit = 300f;

    [Header("Delivery Locations")]
    [HideInInspector] public Transform pickupLocation; 
    [HideInInspector] public Transform deliveryLocation;
}