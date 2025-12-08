using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    [Header("Cấu hình")]
    public float maxOrderDistance = 50f;
    public float scanInterval = 15f; // Quét tìm đơn mỗi 5 giây
    public float playerRating = 5.0f;
    public List<OrderData> orderTemplates; // Các món ăn mẫu (Kéo vào từ Project)

    [Header("Dữ liệu Map (Kéo các điểm vào đây)")]
    public List<LocationPoint> pickupPoints; 
    public List<LocationPoint> deliveryPoints;
    
    [Header("Trạng thái")]
    public bool isOnline = false;
    public bool isAccepted = false; 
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
        isAccepted = false;

        if (orderTemplates.Count == 0 || pickupPoints.Count == 0 || deliveryPoints.Count == 0) return;
        
        // 1. Tạo bản sao đơn hàng
        OrderData template = orderTemplates[Random.Range(0, orderTemplates.Count)];
        currentActiveOrder = Instantiate(template);

        // 2. Chọn địa điểm ngẫu nhiên
        // Logic tìm điểm gần Player
        Transform playerParams = GameObject.FindGameObjectWithTag("Player").transform;
        
        // Lọc ra các điểm Pickup gần Player
        List<LocationPoint> validPickups = new List<LocationPoint>();
        foreach(var p in pickupPoints)
        {
            if (Vector3.Distance(playerParams.position, p.transform.position) <= maxOrderDistance)
                validPickups.Add(p);
        }
        
        if (validPickups.Count == 0) return;

        // Chọn điểm lấy từ danh sách hợp lệ
        LocationPoint startPoint = validPickups[Random.Range(0, validPickups.Count)];
        LocationPoint endPoint = deliveryPoints[Random.Range(0, deliveryPoints.Count)];
    
        // (Tùy chọn) Logic tránh trùng: Nếu lấy và giao cùng 1 chỗ thì random lại điểm giao
        while ( deliveryPoints.Count > 1 && startPoint == endPoint) 
            endPoint = deliveryPoints[Random.Range(0, deliveryPoints.Count)];

        currentActiveOrder.pickupLocation = startPoint.transform;
        currentActiveOrder.deliveryLocation = endPoint.transform;
        Debug.Log($"🔔 ĐƠN MỚI: {currentActiveOrder.itemDescription} | Lấy tại: {startPoint.locationName} -> Giao tới: {endPoint.locationName}");

        if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.ShowNewOrderPopup();
    }

    public void AcceptOrder()
    {
        if (currentActiveOrder == null)
        {
            Debug.LogError("Lỗi: Không có đơn hàng nào (currentActiveOrder is null)");
            return;
        }

        if (GameManager.Instance == null)
        {
             Debug.LogError("Lỗi: GameManager chưa được khởi tạo!");
             return;
        }

        isAccepted = true;
        _orderStartTime = GameManager.Instance.timeOfDay;
        
        // Kiểm tra Location
        if (currentActiveOrder.pickupLocation != null)
        {
            LocationPoint pointScript = currentActiveOrder.pickupLocation.GetComponent<LocationPoint>();
            
            if (pointScript != null) pointScript.ShowVisual(true); 
            else Debug.LogError("Lỗi: Điểm lấy hàng không có script LocationPoint!");
        }
        
        // Hiện thông báo UI
        if (DeliveryUIManager.Instance != null)
            DeliveryUIManager.Instance.ShowNotification("Đã nhận đơn! Hãy đến điểm lấy hàng.");
        
    }

    public void DeclineOrder()
    {
        if (currentActiveOrder != null) Destroy(currentActiveOrder);

        // [Logic giảm tỷ lệ nhận chuyến] thêm sau
        currentActiveOrder = null;
    }

    public void checkLocationArrival(LocationPoint location)
    {
        if (currentActiveOrder == null || !isAccepted) return;
        
        // 1. Kiểm tra lấy hàg
        if (location.transform == currentActiveOrder.pickupLocation)
        {
            location.HideVisual(); // Tắt vòng tròn vàng
            currentActiveOrder.deliveryLocation.GetComponent<LocationPoint>().ShowVisual(false); // Hiện vòng tròn xanh ở điểm giao false = màu xanh
            // Xóa tham chiếu pickup để không trigger lại (hoặc dùng biến bool hasPickedUp)
            // Ở đây mình làm đơn giản là set null cái pickupLocation trong data tạm
            currentActiveOrder.pickupLocation = null;

            DeliveryUIManager.Instance.ShowNotification("Đã lấy hàng! Giao lẹ đi cu.");
        }
        // 2. Kiểm tra giao hàng
        else if (location.transform == currentActiveOrder.deliveryLocation) {
            if (currentActiveOrder.pickupLocation == null)
            {
                location.HideVisual();
                CompleteOrder();
                DeliveryUIManager.Instance.ShowNotification("Done");
            }
        }
    }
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


