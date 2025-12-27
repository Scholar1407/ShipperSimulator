using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    private void Awake()
    {
        if (transform.parent != null)
        {
            transform.SetParent(null); 
        }
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        else Destroy(gameObject);
    }

    // KHAI BÁO CÁC SỰ KIỆN CẦN THIẾT
    // Sự kiện quản lý đơn hàng
    public event Action<string> OnOrderReceived;
    public event Action<float, float> OnOrderCompleted;

    // Sự kiện quản lý thông số liên quan đến player
    public event Action OnPlayerDeath;
    public event Action<float, float> OnMoneyChanged;
    
    // Sự kiện quản lý tương tác bản đồ
    public event Action<string> OnTrafficLightRed;
    public event Action<string> OnEnterBuilding;


    // PHƯƠNG THỨC GỌI SỰ KIỆN (INVOKERS)
    public void OrderReceived(string orderID)
    {
        OnOrderReceived?.Invoke(orderID);
    }

    public void OrderCompleted(float moneyEarned, float rating)
    {
        OnOrderCompleted?.Invoke(moneyEarned, rating);
    }

    public void PlayerDeath()
    {
        OnPlayerDeath?.Invoke();
    }

    public void MoneyChanged(float currentBalance, float amountChanged)
    {
        OnMoneyChanged?.Invoke(currentBalance, amountChanged);
    }

    public void TrafficLightRed(string intersectionID)
    {
        OnTrafficLightRed?.Invoke(intersectionID);
    }

    public void EnterBuilding(string buildingID)
    {
        OnEnterBuilding?.Invoke(buildingID);
    }

}
