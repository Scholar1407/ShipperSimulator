using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class OrderInfo
{
    public string customerName;
    public string pickupLocation;
    public string dropoffLocation;
    public float distanceKm;
    public float price;
    public string messageContent;
}

public class ShipperAppController : MonoBehaviour
{
    [Header("--- DATA CONFIG ---")]
    public List<string> availableNames;
    public List<string> availableLocations;
    public List<string> availableMessages;

    [Header("--- SETTINGS ---")]
    public Vector2 priceRange = new Vector2(15000, 60000);
    public Vector2 distanceRange = new Vector2(1.0f, 15.0f);
    public float gameDayDurationMinutes = 20f;

    [Header("--- UI REFERENCES ---")]
    public TMP_Text currentOrderInfoText;
    public TMP_Text currentPickupText;
    public TMP_Text currentDropoffText;

    public Button messageButton;
    public GameObject messagePanel;
    public TMP_Text messageContentText;

    public Button actionButton;
    public TMP_Text actionButtonText;

    public GameObject minimapPanel;

    public TMP_Text upcoming1Info;
    public TMP_Text upcoming2Info;

    public TMP_Text earningsText;

    // --- PRIVATE VARIABLES ---
    private OrderInfo currentOrder;
    private List<OrderInfo> upcomingOrders = new List<OrderInfo>();

    // TRẠNG THÁI APP
    public bool isAppOnline = false;
    private bool isOrderActive = false;
    private float totalEarnings = 0f;
    private float dayTimer = 0f;
    private int deliveryStep = 0;

    void Start()
    {
        LoadHardcodedData();

        // Đảm bảo nút bấm sạch sẽ sự kiện cũ trước khi thêm mới
        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnActionButtonClick);
        }

        if (messageButton != null)
        {
            messageButton.onClick.RemoveAllListeners();
            messageButton.onClick.AddListener(OnMessageButtonClick);
        }

        // Tắt App lúc đầu
        SetAppStatus(false);
    }

    void Update()
    {
        if (isAppOnline)
        {
            dayTimer += Time.deltaTime;
        }
    }

    void LoadHardcodedData()
    {
        // ... (Giữ nguyên dữ liệu cũ của bạn hoặc dùng mẫu dưới đây)
        if (availableNames == null || availableNames.Count == 0)
            availableNames = new List<string> { 
                "Nguyễn Văn A", "Trần Thị B", "Lê Văn C" 
            };

        if (availableLocations == null || availableLocations.Count == 0)
            availableLocations = new List<string> { 
                "Cơm Tấm", "Trà Sữa", "Phở Bò" 
            };
        if (availableMessages == null || availableMessages.Count == 0)
            availableMessages = new List<string> { 
                "Giao nhanh nhé!", "Gọi khi đến nơi.", "Cam ơn!", "Để đồ ăn nóng nhé!"      
            };
    }

    // --- LOGIC ON/OFF ---
    public void TogglePower()
    {
        // Đảo ngược trạng thái hiện tại
        SetAppStatus(!isAppOnline);
    }

    public void SetAppStatus(bool status)
    {
        isAppOnline = status;
        Debug.Log("App Status: " + (isAppOnline ? "ONLINE" : "OFFLINE"));

        if (isAppOnline)
        {
            // BẬT:
            ResetActionButton(); // Đặt lại nút về màu Xanh
            GenerateInitialOrders();
            UpdateUI();
        }
        else
        {
            // TẮT:
            ResetActionButton(); // Vẫn đặt lại nút về màu Xanh (để lần sau bật lên nó đẹp)

            isOrderActive = false;
            deliveryStep = 0;
            upcomingOrders.Clear();
            currentOrder = null;

            ClearUI();

            if (messagePanel) messagePanel.SetActive(false);
            if (minimapPanel) minimapPanel.SetActive(false);
        }
    }

    // Hàm riêng để Reset nút Accept (Sửa lỗi nút không đổi màu)
    void ResetActionButton()
    {
        if (actionButtonText) actionButtonText.text = "Accept Orders";
        if (actionButton) actionButton.GetComponent<Image>().color = Color.green;
    }

    void ClearUI()
    {
        if (currentOrderInfoText) currentOrderInfoText.text = "";
        if (currentPickupText) currentPickupText.text = "";
        if (currentDropoffText) currentDropoffText.text = "";
        if (upcoming1Info) upcoming1Info.text = "";
        if (upcoming2Info) upcoming2Info.text = "";
    }

    void GenerateInitialOrders()
    {
        currentOrder = CreateRandomOrder();
        upcomingOrders.Add(CreateRandomOrder());
        upcomingOrders.Add(CreateRandomOrder());
    }

    OrderInfo CreateRandomOrder()
    {
        OrderInfo newOrder = new OrderInfo();
        // Kiểm tra an toàn để tránh lỗi nếu list rỗng
        if (availableNames.Count > 0) newOrder.customerName = availableNames[Random.Range(0, availableNames.Count)];
        if (availableLocations.Count > 0)
        {
            newOrder.pickupLocation = availableLocations[Random.Range(0, availableLocations.Count)];
            string dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
            int safety = 0;
            while (dropLoc == newOrder.pickupLocation && safety < 10)
            {
                dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
                safety++;
            }
            newOrder.dropoffLocation = dropLoc;
        }
        if (availableMessages.Count > 0) newOrder.messageContent = availableMessages[Random.Range(0, availableMessages.Count)];

        newOrder.distanceKm = Mathf.Round(Random.Range(distanceRange.x, distanceRange.y) * 10f) / 10f;
        newOrder.price = Mathf.Round(Random.Range(priceRange.x, priceRange.y) / 1000f) * 1000f;

        return newOrder;
    }

    // --- BUTTON ACTIONS ---
    void OnActionButtonClick()
    {
        Debug.Log("Action Button Clicked! AppOnline: " + isAppOnline);

        if (!isAppOnline) return;

        if (!isOrderActive)
        {
            // ACCEPT
            isOrderActive = true;
            deliveryStep = 1;
            if (actionButtonText) actionButtonText.text = "Cancel Order";
            if (actionButton) actionButton.GetComponent<Image>().color = Color.red;
            if (minimapPanel) minimapPanel.SetActive(true);
            Debug.Log("Order Accepted");
        }
        else
        {
            // CANCEL
            isOrderActive = false;
            deliveryStep = 0;

            // Reset lại đơn hàng mới
            ResetActionButton();
            if (minimapPanel) minimapPanel.SetActive(false);
            if (messagePanel) messagePanel.SetActive(false);

            currentOrder = CreateRandomOrder();
            UpdateUI();
            Debug.Log("Order Cancelled");
        }
    }

    void OnMessageButtonClick()
    {
        if (!isAppOnline) return;

        if (messagePanel)
        {
            bool newState = !messagePanel.activeSelf;
            messagePanel.SetActive(newState);

            // Chỉ cập nhật text khi bật lên
            if (newState && currentOrder != null)
            {
                if (messageContentText)
                    messageContentText.text = $"<color=yellow>{currentOrder.customerName}:</color>\n{currentOrder.messageContent}";
            }
        }
    }

    void UpdateUI()
    {
        if (!isAppOnline || currentOrder == null) return;

        if (currentOrderInfoText) currentOrderInfoText.text = "Name: " + currentOrder.customerName;
        if (currentPickupText) currentPickupText.text = $"{currentOrder.pickupLocation} - {currentOrder.dropoffLocation}";
        if (currentDropoffText) currentDropoffText.text = $"{currentOrder.distanceKm}km - {currentOrder.price:N0}đ";

        if (upcomingOrders.Count >= 2)
        {
            if (upcoming1Info)
                upcoming1Info.text = $"{upcomingOrders[0].price:N0}đ - {upcomingOrders[0].distanceKm}km";

            if (upcoming2Info)
                upcoming2Info.text = $"{upcomingOrders[1].price:N0}đ - {upcomingOrders[1].distanceKm}km";
        }

        if (earningsText) earningsText.text = $"{totalEarnings:N0} đ";
    }

    // --- TRIGGERS ---
    public void ArrivedAtPickup() { if (isAppOnline && isOrderActive && deliveryStep == 1) deliveryStep = 2; }
    public void ArrivedAtDropoff() { if (isAppOnline && isOrderActive && deliveryStep == 2) CompleteOrder(); }

    void CompleteOrder()
    {
        totalEarnings += currentOrder.price;
        isOrderActive = false;
        deliveryStep = 0;

        if (minimapPanel) minimapPanel.SetActive(false);
        if (messagePanel) messagePanel.SetActive(false);
        ResetActionButton();

        currentOrder = upcomingOrders[0];
        upcomingOrders[0] = upcomingOrders[1];
        upcomingOrders[1] = CreateRandomOrder();
        UpdateUI();
    }

    // --- CHEAT CODE (Dùng để test nhanh) ---
    [ContextMenu("Cheat: Đến Điểm Lấy Hàng")]
    public void CheatPickup()
    {
        if (isAppOnline && isOrderActive)
        {
            deliveryStep = 1; // Set trạng thái đang đi lấy
            ArrivedAtPickup();
            Debug.Log("Đã hack: Đến điểm lấy hàng!");
            UpdateUI(); // Cập nhật lại giao diện (để xem nó có đổi trạng thái ko)
        }
    }

    [ContextMenu("Cheat: Hoàn Thành Đơn")]
    public void CheatComplete()
    {
        if (isAppOnline && isOrderActive)
        {
            deliveryStep = 2; // Giả bộ là đã lấy hàng rồi
            ArrivedAtDropoff(); // Gọi hàm giao hàng
            Debug.Log("Đã hack: Hoàn thành đơn!");
        }
    }
}