using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    [Header("Cấu hình")]
    public float maxOrderDistance = 50f;
    public List<OrderData> orderTemplates;

    [Header("Cấu hình Uy Tín & Thời Gian")]
    [Range(0, 100)] public float currentReputation = 100f; // Mặc định 100 điểm uy tín
    public float penaltyOnDecline = 15f; // Hủy đơn trừ 15 điểm
    public float rewardOnComplete = 5f;  // Xong đơn cộng 5 điểm
    public float minSpawnTime = 5f;  // Khi uy tín 100: 5s có 1 đơn
    public float maxSpawnTime = 30f; // Khi uy tín 0: 30s mới có 1 đơn
    
    [Header("Dữ liệu Map (Kéo các điểm vào đây)")]
    public List<LocationPoint> pickupPoints; 
    public List<LocationPoint> deliveryPoints;
    
    [Header("Trạng thái")]
    public bool isOnline = false;
    public bool isAccepted = false;
    public bool hasPickedUp = false;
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
            // 1. Tính toán thời gian chờ dựa trên uy tín hiện tại
            // Uy tín 100 -> Chờ minSpawnTime (2s)
            // Uy tín 0 -> Chờ maxSpawnTime (10s)
            float currentInterval = Mathf.Lerp(maxSpawnTime, minSpawnTime, currentReputation / 100f);

            if (isOnline && currentActiveOrder == null)
            {
                Debug.Log($"⏳ Đang tìm đơn... Uy tín: {currentReputation}/100 -> Chờ: {currentInterval:F1}s");
            }

            // 2. Chờ hết thời gian này
            yield return new WaitForSeconds(currentInterval);

            // 3. Sau khi chờ xong, thử tạo đơn (nếu đang Online và chưa có đơn)
            if (isOnline && currentActiveOrder == null)
                TryGenerateOrder();
        }
    }

    private void TryGenerateOrder()
    {
        CreateOrder();
    }

    private void CreateOrder()
    {
        isAccepted = false;
        hasPickedUp = false;
        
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
        
        if (DatabaseManager.Instance != null)
        {
            // Lấy tên địa điểm từ LocationPoint
            string pickupName = currentActiveOrder.pickupLocation.GetComponent<LocationPoint>().locationName;
            string dropoffName = currentActiveOrder.deliveryLocation.GetComponent<LocationPoint>().locationName;

            // Gọi Database lưu trạng thái "Đã nhận"
            DatabaseManager.Instance.LogAcceptedOrder(pickupName, dropoffName, currentActiveOrder.basePayment);
        }
    }

    public void DeclineOrder()
    {
        ModifyReputation(-penaltyOnDecline);
        Debug.LogWarning($"❌ Đã hủy đơn! Uy tín giảm còn: {currentReputation}");
        if (DatabaseManager.Instance != null && currentActiveOrder != null)
        {
            string pickupName = currentActiveOrder.pickupLocation.GetComponent<LocationPoint>().locationName;
            string dropoffName = currentActiveOrder.deliveryLocation.GetComponent<LocationPoint>().locationName;

            DatabaseManager.Instance.LogDeclinedOrder(pickupName, dropoffName, currentActiveOrder.basePayment);
        }

        if (currentActiveOrder != null) Destroy(currentActiveOrder);

        // [Logic giảm tỷ lệ nhận chuyến] thêm sau
        currentActiveOrder = null;
    }

    public void checkLocationArrival(LocationPoint location)
    {
        if (currentActiveOrder == null || !isAccepted) return;
        
        // 1. Kiểm tra lấy hàg
        if (!hasPickedUp && location.transform == currentActiveOrder.pickupLocation)
        {
            location.HideVisual(); 
            if (currentActiveOrder.deliveryLocation != null)
                currentActiveOrder.deliveryLocation.GetComponent<LocationPoint>().ShowVisual(true); 
                

            hasPickedUp = true; 

            if (DeliveryUIManager.Instance != null)
                DeliveryUIManager.Instance.ShowNotification("Đã lấy hàng! Hãy đi giao.");
        }
        // 2. Kiểm tra giao hàng
        else if (hasPickedUp && location.transform == currentActiveOrder.deliveryLocation)
        {
            location.HideVisual();
            CompleteOrder();
            
            if (DeliveryUIManager.Instance != null)
                DeliveryUIManager.Instance.ShowNotification("Giao thành công!");
        }
    }
    
    public void CompleteOrder()
    {
        if (currentActiveOrder == null) return;
        ModifyReputation(rewardOnComplete);
        float timeSpent = GameManager.Instance.timeOfDay - _orderStartTime;
        float finalPayment = CalculatePayment(currentActiveOrder.basePayment, timeSpent); 

        if (MoneyManager.Instance != null) 
            MoneyManager.Instance.AddMoney(finalPayment);
        
        if (DatabaseManager.Instance != null)
        {
            // pickupLocation vẫn tồn tại, lấy tên thoải mái
            string pickupName = currentActiveOrder.pickupLocation.GetComponent<LocationPoint>().locationName;
            string dropoffName = currentActiveOrder.deliveryLocation.GetComponent<LocationPoint>().locationName;

            DatabaseManager.Instance.CompleteOrder(pickupName, dropoffName, currentActiveOrder.basePayment);
        }

        Debug.Log($"✅ Giao thành công kiện hàng: {currentActiveOrder.itemDescription}. Nhận {finalPayment}đ");
        
        // Hủy đơn hàng hiện tại
        Destroy(currentActiveOrder); 
        currentActiveOrder = null;
        isAccepted = false;
        hasPickedUp = false;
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

    private void ModifyReputation(float amount)
    {
        currentReputation += amount;
        currentReputation = Mathf.Clamp(currentReputation, 0f, 100f);
        // (Optional) Sau này nếu muốn lưu uy tín vào Database thì gọi ở đây:
        // if (DatabaseManager.Instance != null) DatabaseManager.Instance.UpdateReputation(currentReputation);
    }

    private float CalculatePayment(float basePayment, float timeSpent)
    {
        float bonusMultiplier = Random.Range(-1407f, 1407f);
        return basePayment + bonusMultiplier;
    }
}


