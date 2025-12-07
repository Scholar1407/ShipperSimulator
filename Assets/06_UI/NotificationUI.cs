using UnityEngine;
using TMPro;
using System.Collections;

public class NotificationUI : MonoBehaviour
{
    [Header("Popup References")]
    public GameObject notificationPanel;
    public TMP_Text notificationText;

    void Start()
    {
        if (notificationPanel) notificationPanel.SetActive(false);

        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnOrderReceived += HandleOrderReceived;
            EventManager.Instance.OnMoneyChanged += HandleMoneyChanged;
        }
    }

    void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnOrderReceived -= HandleOrderReceived;
            EventManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
        }
    }

    void HandleOrderReceived(string orderID)
    {
        ShowPopup($"ĐƠN MỚI TẠI: {orderID}", Color.green);
    }

    // --- SỬA LOGIC HIỂN THỊ TIỀN ---
    void HandleMoneyChanged(float currentBalance, float amountChanged)
    {
        // NotificationUI chỉ quan tâm số tiền biến động (amountChanged)

        if (amountChanged > 0)
        {
            // Cộng tiền (Màu vàng)
            ShowPopup($"+{amountChanged:N0}đ", Color.yellow);
        }
        else if (amountChanged < 0)
        {
            // Trừ tiền (Màu đỏ)
            // Dùng Math.Abs để hiển thị số dương trong thông báo nếu muốn (VD: Thanh toán 25k)
            ShowPopup($"-{amountChanged:N0}đ", Color.red);
        }
    }

    void ShowPopup(string message, Color color)
    {
        StopAllCoroutines();
        StartCoroutine(PopupRoutine(message, color));
    }

    IEnumerator PopupRoutine(string message, Color textColor)
    {
        if (notificationPanel && notificationText)
        {
            notificationText.text = message;
            notificationText.color = textColor;
            notificationPanel.SetActive(true);
            yield return new WaitForSeconds(3f);
            notificationPanel.SetActive(false);
        }
    }
}