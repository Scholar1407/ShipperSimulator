using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    [Header("Cấu hình")]
    public float scanInterval = 5f; // Quét tìm đơn mỗi 5 giây
    public float playerRating = 5.0f;
    public List<OrderData> orderTemplates; // Các món ăn mẫu (Kéo vào từ Project)

    [Header("Dữ liệu Map (Kéo các điểm vào đây)")]
    public List<LocationPoint> pickupPoints; 
    public List<LocationPoint> deliveryPoints;

    [Header("Trạng thái")]
    public bool isOnline = true;
    public OrderData currentActiveOrder; 
    private float _orderStartTime;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(OrderGenerationLoop());
    } 

    IEnumerator OrderGenerationLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(scanInterval);
            if (isOnline && currentActiveOrder == null)
                TryGenerateOrder();
        }
    }

    private void TryGenerateOrder()
    {
        if (Random.value > (playerRating / 5.0f)) return;
        CreateOrder();
    }

    private void CreateOrder()
    {
        if (orderTemplates.Count == 0 || pickupPoints.Count == 0 || deliveryPoints.Count == 0) return;
        
        // 1. Tạo bản sao đơn hàng
        OrderData template = orderTemplates[Random.Range(0, orderTemplates.Count)];
        currentActiveOrder = Instantiate(template);

        // 2. Chọn địa điểm ngẫu nhiên
        LocationPoint startPoint = pickupPoints[Random.Range(0, pickupPoints.Count)];
        LocationPoint endPoint = deliveryPoints[Random.Range(0, deliveryPoints.Count)];
    
        // (Tùy chọn) Logic tránh trùng: Nếu lấy và giao cùng 1 chỗ thì random lại điểm giao
        while ( deliveryPoints.Count > 1 && startPoint == endPoint) 
            endPoint = deliveryPoints[Random.Range(0, deliveryPoints.Count)];

        currentActiveOrder.pickupLocation = startPoint.transform;
        currentActiveOrder.deliveryLocation = endPoint.transform;
        Debug.Log($"🔔 ĐƠN MỚI: {currentActiveOrder.itemDescription} | Lấy tại: {startPoint.locationName} -> Giao tới: {endPoint.locationName}");

        AcceptOrder(); //test
    }

    public void AcceptOrder()
    {
        if (currentActiveOrder == null) return;
        _orderStartTime = GameManager.Instance.timeOfDay;
        Debug.Log("Đã nhận đơn! Bắt đầu tính giờ.");

        // Gửi sự kiện cập nhật UI (Hy sẽ làm)
        // EventManager.Instance.OrderAccepted(currentActiveOrder);
    }

    // public void DeclineOrder()
    // {
    //     // [Logic giảm tỷ lệ nhận chuyến] thêm sau
    //     _currentActiveOrder = null;
    // }

    public void CompleteOrder()
    {
        if (currentActiveOrder == null) return;

        float timeSpent = GameManager.Instance.timeOfDay - _orderStartTime;
        float finalPayment = CalculatePayment(currentActiveOrder.basePayment, timeSpent); 

        if (MoneyManager.Instance != null) 
            MoneyManager.Instance.AddMoney(finalPayment);
        
        Debug.Log($"✅ Giao thành công kiện hàng: {currentActiveOrder.itemDescription}. Nhận {finalPayment}đ");
        
        // Hủy đơn hàng hiện tại
        Destroy(currentActiveOrder); 
        currentActiveOrder = null;
    }

    private float CalculateRating(float timeSpent)
    {
        if (currentActiveOrder == null) return 0f;

        float timeLimit = currentActiveOrder.baseTimeLimit * (GameManager.Instance.gameSpeed / 3600f); // Quy đổi thời gian giới hạn sang giờ game
        if (timeSpent <= timeLimit) return 5f;
        else if (timeSpent <= timeLimit * 1.5f) return 3f;
        else return 1f;

        // [Logic quá thời gian giảm sao] thêm sau
    }

    private float CalculatePayment(float basePayment, float timeSpent)
    {
        float bonusMultiplier = 1.0f;
        float currentTime = GameManager.Instance.timeOfDay;

        if (currentTime >= 17f && currentTime <= 19f) bonusMultiplier = 1.25f;
        if (CalculateRating(timeSpent) < 5f) bonusMultiplier -= 0.1f;

        // [Logic khoảng cách] thêm sau vì đợi map 
        // return basePayment * distance * bonusMultiplier; // Sẽ dùng khi có distance
        
        return basePayment * bonusMultiplier;
    }
}


