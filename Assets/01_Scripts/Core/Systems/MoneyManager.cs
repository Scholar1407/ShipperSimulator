using UnityEngine;
using UnityEngine.SceneManagement;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("Current Balance")]
    [SerializeField] private float currentMoney = 0;

    void Start()
    {
        Invoke(nameof(LoadSavedMoney), 0.1f);
    }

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Invoke(nameof(LoadSavedMoney), 0.1f);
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

        // 1. Cập nhật vào Database (Lưu file game.db)
        if (DatabaseManager.Instance != null)
        {
            DatabaseManager.Instance.UpdateMoneyInDB(currentMoney);
        }

        // 2. Báo cho UI thông qua EventManager
        if (EventManager.Instance != null)
        {
            EventManager.Instance.MoneyChanged(currentMoney, -amount);
        }
        
        return true;
    }
    
    void LoadSavedMoney()
    {
        if (DatabaseManager.Instance != null && DatabaseManager.Instance.CurrentProfile != null)
        {
            // Lấy tiền từ DB
            currentMoney = DatabaseManager.Instance.CurrentProfile.CurrentMoney;
            
            if (EventManager.Instance != null)
            {
                EventManager.Instance.MoneyChanged(currentMoney, 0);
            }
        }   
    }
}