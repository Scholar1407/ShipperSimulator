using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }
    [Header("Current Balance")]
    [SerializeField] private float currentMoney = 36000f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public float GetCurrentMoney()
    {
        return currentMoney;
    }

    // Phương thức thêm tiền (Thu nhập từ giao hàng)
    public void AddMoney(float amount)
    {
        currentMoney += amount;
        Debug.Log($"Nhận tiền: +{amount}. Số dư mới: {currentMoney}");
    }
    
    // Phương thức trừ tiền (Chi tiêu, Phạt, Sửa xe)
    public bool SpendMoney(float amount)
    {
        if (amount > currentMoney)
        {
            Debug.LogWarning("Không đủ tiền để chi tiêu!");
            return false;
        }

        currentMoney -= amount;
        // Gọi sự kiện để UI của Hy cập nhật
        Debug.Log($"Chi tiêu: -{amount}. Số dư mới: {currentMoney}");
        return true;
    }
}
