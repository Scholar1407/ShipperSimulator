using UnityEngine;
using TMPro;
using System.Collections;

public class BankUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text balanceText;

    // Biến lưu tiền để kiểm tra sự thay đổi
    private float lastMoneyValue = -1f;

    void OnEnable()
    {
        // 1. Cập nhật ngay lập tức nếu có thể
        if (MoneyManager.Instance != null)
        {
            UpdateUI(MoneyManager.Instance.GetCurrentMoney());
        }

        // 2. Đăng ký sự kiện (Cách chính thống)
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnMoneyChanged += HandleMoneyChanged;
        }

        // 3. Chạy Coroutine kiểm tra định kỳ (Cách dự phòng an toàn)
        StartCoroutine(AutoRefreshRoutine());
    }

    void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
        }
        StopAllCoroutines();
    }

    // Nhận sự kiện từ EventManager (Sửa lại cho khớp với 2 tham số)
    void HandleMoneyChanged(float currentBalance, float amountChanged)
    {
        // BankUI chỉ quan tâm tổng tiền (currentBalance)
        UpdateUI(currentBalance);
    }

    // Hàm cập nhật giao diện
    void UpdateUI(float currentMoney)
    {
        // Chỉ cập nhật nếu số tiền thực sự thay đổi hoặc lần đầu tiên (-1)
        if (Mathf.Abs(lastMoneyValue - currentMoney) > 0.1f || lastMoneyValue < 0)
        {
            lastMoneyValue = currentMoney;

            if (balanceText != null)
            {
                balanceText.text = $"{currentMoney:N0}";
            }
        }
    }

    // --- CƠ CHẾ TỰ ĐỘNG SỬA LỖI ---
    IEnumerator AutoRefreshRoutine()
    {
        while (true)
        {
            if (MoneyManager.Instance != null)
            {
                UpdateUI(MoneyManager.Instance.GetCurrentMoney());
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}