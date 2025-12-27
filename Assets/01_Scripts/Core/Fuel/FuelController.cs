using UnityEngine;
using UnityEngine.UI;

public class FuelController : MonoBehaviour
{
    [Header("Cấu hình Xăng")]
    public float maxFuel = 100f;
    public float currentFuel;
    public float fuelConsumptionRate = 5f; // Xăng tốn mỗi giây khi chạy

    [Header("UI")]
    public Image fuelBarImage; // Dùng Image Type: Filled
    public GameObject fuelUIParent; // Cái khung chứa thanh xăng (để bật tắt)

    void Start()
    {
        if (!GlobalGameState.IsFuelSaved && !PlayerPrefs.HasKey("Save_Fuel"))
        {
            currentFuel = maxFuel;
        }
        UpdateUI();
        ToggleFuelUI(false); // Mặc định ẩn khi chưa lên xe
    }

    public void ConsumeFuel(float amount)
    {
        currentFuel -= amount;
        if (currentFuel < 0) currentFuel = 0;
        UpdateUI();
    }

    public void RefillFuel(float amount)
    {
        currentFuel += amount;
        if (currentFuel > maxFuel) currentFuel = maxFuel;
        UpdateUI();
    }

    public bool HasFuel()
    {
        return currentFuel > 0;
    }

    public void ToggleFuelUI(bool isVisible)
    {
        if (fuelUIParent != null) fuelUIParent.SetActive(isVisible);
    }

    void UpdateUI()
    {
        if (fuelBarImage != null)
        {
            fuelBarImage.fillAmount = currentFuel / maxFuel;
            
            // Đổi màu: Hết xăng thì đỏ, còn xăng thì vàng/xanh (Optional)
            fuelBarImage.color = currentFuel <= 0 ? Color.red : Color.yellow;
        }
    }
}