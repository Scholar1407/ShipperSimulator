using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TuitionAppController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI statusText; // VD: "Đã đóng: 5tr / 20tr"
    public Slider progressSlider;      // Thanh trượt %
    public TMP_InputField amountInput; // Ô nhập tiền
    public Button payButton;           // Nút "Thanh Toán"
    public TextMeshProUGUI feedbackText; // Thông báo lỗi/thành công

    // private float tuitionGoal = 7500000f;

    void Start()
    {
        // Gán sự kiện cho nút Pay
        if (payButton != null) 
            payButton.onClick.AddListener(OnPayButtonClicked);
    }

    void OnEnable()
    {
        UpdateUI();
        if (feedbackText != null) feedbackText.text = "";
    }

    void UpdateUI()
    {
        if (DatabaseManager.Instance != null && DatabaseManager.Instance.CurrentProfile != null)
        {
            var profile = DatabaseManager.Instance.CurrentProfile;
            float currentPaid = profile.CurrentTuitionPaid;
            float total = profile.TotalTuition;

            // Cập nhật Slider
            if (progressSlider != null) 
                progressSlider.value = currentPaid / total;

            // Cập nhật Text
            if (statusText != null) 
                statusText.text = $"{FormatMoney(currentPaid)} / {FormatMoney(total)}";
                
            // Kiểm tra Win
            if (currentPaid >= total)
            {
                if (feedbackText) feedbackText.text = "ĐÃ HOÀN THÀNH HỌC PHÍ!";
                payButton.interactable = false;
                Debug.Log("🎉 WIN GAME: Player đã đóng đủ học phí!");
            }
        }
    }

    void OnPayButtonClicked()
    {
        if (string.IsNullOrEmpty(amountInput.text)) return;

        if (float.TryParse(amountInput.text, out float amountToPay))
        {
            if (amountToPay <= 0) 
            {
                ShowFeedback("Số tiền không hợp lệ!", Color.red);
                return;
            }

            // 1. Kiểm tra tiền túi
            if (MoneyManager.Instance.GetCurrentMoney() < amountToPay)
            {
                ShowFeedback("Không đủ số dư!", Color.red);
                return;
            }

            // 2. Kiểm tra có đóng lố không (Optional)
            var profile = DatabaseManager.Instance.CurrentProfile;
            float remaining = profile.TotalTuition - profile.CurrentTuitionPaid;
            if (amountToPay > remaining)
            {
                amountToPay = remaining; // Chỉ đóng vừa đủ phần còn thiếu
            }

            // 3. Thực hiện giao dịch
            if (MoneyManager.Instance.SpendMoney(amountToPay))
            {
                DatabaseManager.Instance.PayTuitionToDB(amountToPay);
                ShowFeedback($"Đã đóng {FormatMoney(amountToPay)} thành công!", Color.green);
                amountInput.text = ""; // Xóa ô nhập
                UpdateUI();
            }
        }
        else
        {
            ShowFeedback("Vui lòng nhập số!", Color.red);
        }
    }

    void ShowFeedback(string msg, Color color)
    {
        if (feedbackText != null)
        {
            feedbackText.text = msg;
            feedbackText.color = color;
        }
    }

    // Hàm phụ trợ format tiền cho đẹp (VD: 1,000,000)
    string FormatMoney(float money)
    {
        return money.ToString("N0") + "đ";
    }
}