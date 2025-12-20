using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu bạn dùng TextMeshPro (khuyên dùng)

public class GasStationUIManager : MonoBehaviour
{
    public static GasStationUIManager Instance;

    [Header("UI Components")]
    public GameObject uiPanel;
    public TMP_InputField moneyInput; 
    public TextMeshProUGUI feedbackText; // Dòng chữ báo lỗi/thành công
    
    [Header("Cấu hình Tỉ giá")]
    public float moneyPerFuelUnit = 500f; // 500 tiền = 1 xăng

    private FuelController currentVehicleFuel; // Xe đang đứng chờ đổ

    void Awake()
    {
        Instance = this;
        // Ẩn UI lúc đầu
        if (uiPanel != null) uiPanel.SetActive(false);
    }

    // Hàm này được gọi từ cây xăng (GasPump)
    public void OpenGasStationUI(FuelController vehicle)
    {
        currentVehicleFuel = vehicle;
        uiPanel.SetActive(true);
        moneyInput.text = ""; 
        feedbackText.text = ""; 
        
        // Pause game nếu muốn (Optional)
        // Time.timeScale = 0; 

        // KHÓA DI CHUYỂN: Báo cho DeliveryUIManager biết UI đang mở
        if (DeliveryUIManager.Instance != null)
        {
            DeliveryUIManager.Instance.isUIOpen = true;
        }
    }

    public void CloseGasStationUI()
    {
        uiPanel.SetActive(false);
        currentVehicleFuel = null;
        // Time.timeScale = 1;

        // MỞ KHÓA DI CHUYỂN: Báo cho DeliveryUIManager biết UI đã đóng
        if (DeliveryUIManager.Instance != null)
        {
            DeliveryUIManager.Instance.isUIOpen = false;
        }
    }

    // Gắn hàm này vào nút CONFIRM
    public void OnConfirmRefill()
    {
        if (currentVehicleFuel == null) return;

        // 1. Kiểm tra Input có phải số không
        if (int.TryParse(moneyInput.text, out int moneyToSpend))
        {
            if (moneyToSpend <= 0)
            {
                feedbackText.text = "Vui lòng nhập số tiền hợp lệ!";
                feedbackText.color = Color.red;
                return;
            }

            // Dùng MoneyManager để thực hiện giao dịch
            if (MoneyManager.Instance != null && MoneyManager.Instance.SpendMoney(moneyToSpend))
            {
                // Nếu trừ tiền thành công (đã bao gồm lưu DB và báo UI)
                float fuelAmount = (float)moneyToSpend / moneyPerFuelUnit;
                currentVehicleFuel.RefillFuel(fuelAmount);

                feedbackText.text = $"Đã đổ {fuelAmount:F1} lít xăng!";
                feedbackText.color = Color.green;
                
                Invoke("CloseGasStationUI", 1.5f);
            }
            else
            {
                feedbackText.text = "Bạn không đủ tiền!";
                feedbackText.color = Color.red;
            }
        }
        else
        {
            feedbackText.text = "Vui lòng chỉ nhập số!";
            feedbackText.color = Color.red;
        }
    }
}