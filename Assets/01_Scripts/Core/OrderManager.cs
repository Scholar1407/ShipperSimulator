using UnityEngine;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    [Header("Order Generation")]
    public List<OrderData> availableOrders; // Danh sách đơn hàng mẫu (Hy tạo)
    public float orderFrequency = 120f; // Tần suất tạo đơn hàng mới (giây game)
    private float _nextOrderTime;


    [Header("Order Data")]
    private OrderData _currentActiveOrder;
    private float _orderStartTime;

    void Start()
    {
        _nextOrderTime = Time.time + orderFrequency;
    } 


    void Update()
    {
        // Tự động tạo đơn hàng ngẫu nhiên (nếu không có đơn hàng hiện tại)
        if (_currentActiveOrder == null && Time.time >= _nextOrderTime)
        {
            GenerateRandomOrder();
            _nextOrderTime = Time.time + orderFrequency;
        }
    }

    public void GenerateRandomOrder()
    {
        if (availableOrders == null || availableOrders.Count == 0) return;
        
        // Chọn ngẫu nhiên đơn hàng từ danh sách mẫu
        OrderData randomOrder = availableOrders[Random.Range(0, availableOrders.Count)];
        _currentActiveOrder = randomOrder;

        // Thông báo cho người chơi
        EventManager.Instance.OrderReceived(_currentActiveOrder.itemDescription);
    }

    public void AcceptOrder()
    {
        if (_currentActiveOrder == null) return;
        _orderStartTime = GameManager.Instance.timeOfDay;
    }

    public void DeclineOrder()
    {
        // [Logic giảm tỷ lệ nhận chuyến] thêm sau
        _currentActiveOrder = null;
    }

    public void CompleteOrder()
    {
        if (_currentActiveOrder == null) return;

        float timeSpent = GameManager.Instance.timeOfDay - _orderStartTime;
        float finalRating = CalculateRating(timeSpent);
        float finalPayment = CalculatePayment(_currentActiveOrder.basePayment, timeSpent); // [Nhân logic giờ cao điểm] thêm sau

        if (MoneyManager.Instance != null) 
            MoneyManager.Instance.AddMoney(finalPayment);
            
        EventManager.Instance.OrderCompleted(finalPayment, finalRating);
        _currentActiveOrder = null;
    }

    private float CalculateRating(float timeSpent)
    {
        if (_currentActiveOrder == null) return 0f;

        float timeLimit = _currentActiveOrder.baseTimeLimit * (GameManager.Instance.gameSpeed / 3600f); // Quy đổi thời gian giới hạn sang giờ game
        if (timeSpent <= timeLimit)
        {
            return 5f; // Hoàn thành đúng hạn
        }
        else if (timeSpent <= timeLimit * 1.5f)
        {
            return 3f; // Trễ nhẹ
        }
        else
        {
            return 1f; // Trễ nặng
        }

        // [Logic quá thời gian giảm sao] thêm sau
    }

    private float CalculatePayment(float basePayment, float timeSpent)
    {
        // Tạm thời Chỉ áp dụng hệ số đơn giản cho Giờ cao điểm (ví dụ: 17h-19h)
        float bonusMultiplier = 1.0f;
        float currentTime = GameManager.Instance.timeOfDay;

        if (GameManager.Instance.timeOfDay >= 17f && GameManager.Instance.timeOfDay <= 19f) 
        {
            bonusMultiplier = 1.25f;
        }
        
        if (CalculateRating(timeSpent) < 5f)
        {
            bonusMultiplier -= 0.1f;
        }
        // [Logic khoảng cách] thêm sau vì đợi map 
        // return basePayment * distance * bonusMultiplier; // Sẽ dùng khi có distance
        
        return basePayment * bonusMultiplier; // Tạm thời chỉ nhân hệ số giờ cao điểm
    }
}


