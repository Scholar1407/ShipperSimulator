using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("Current Balance")]
    [SerializeField] private float currentMoney = 36000f; // Số dư khởi điểm

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public float GetCurrentMoney()
    {
        return currentMoney;
    }

    public void AddMoney(float amount)
    {
        currentMoney += amount;
        Debug.Log($"Nhận tiền: +{amount}. Số dư mới: {currentMoney}");

        // --- FIX: GỌI EVENT MANAGER ĐỂ UI BIẾT MÀ CẬP NHẬT ---
        if (EventManager.Instance != null)
        {
            // Gửi tổng số tiền mới nhất đi
            EventManager.Instance.MoneyChanged(currentMoney, amount);
        }
    }

    public bool SpendMoney(float amount)
    {
        if (amount > currentMoney)
        {
            Debug.LogWarning("Không đủ tiền để chi tiêu!");
            return false;
        }

        currentMoney -= amount;
        Debug.Log($"Chi tiêu: -{amount}. Số dư mới: {currentMoney}");

        // --- FIX: GỌI EVENT MANAGER ---
        if (EventManager.Instance != null)
        {
            EventManager.Instance.MoneyChanged(currentMoney, -amount);
        }
        return true;
    }
}