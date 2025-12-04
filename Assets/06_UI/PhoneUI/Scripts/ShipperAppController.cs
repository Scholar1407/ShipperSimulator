using UnityEngine;
using UnityEngine.UI;
using System.Collections;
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
    [Header("--- QUẢN LÝ VỊ TRÍ (Kéo các địa điểm trên Map vào đây) ---")]
    public List<Transform> deliveryZones; // LIST QUAN TRỌNG: Chứa các điểm giao/nhận thực tế

    [Header("--- DATA CONFIG (Tên khách & Tin nhắn) ---")]
    public List<string> availableNames;
    public List<string> availableMessages;

    [Header("--- SETTINGS ---")]
    public Vector2 priceRange = new Vector2(15000, 60000);
    public Vector2 distanceRange = new Vector2(1.0f, 15.0f);

    [Header("--- UI CHÍNH ---")]
    public TMP_Text currentOrderInfoText;
    public TMP_Text currentPickupText;
    public TMP_Text currentDropoffText;
    public Button actionButton;
    public TMP_Text actionButtonText;
    public GameObject minimapPanel;
    public TMP_Text upcoming1Info;
    public TMP_Text upcoming2Info;

    [Header("--- UI MESSAGE ---")]
    public Button messageButton;
    public GameObject messagePanel;
    public TMP_Text messageContentText;

    [Header("--- UI TIỀN & THỐNG KÊ ---")]
    public TMP_Text earningsText;       // Hiển thị tiền hiện có
    public TMP_Text statsText;          // Hiển thị thống kê (VD: 5 đơn - 200k)

    [Header("--- UI THÔNG BÁO (Popup) ---")]
    public GameObject notificationPanel; // Panel thông báo hoàn thành
    public TMP_Text notificationText;    // Text nội dung thông báo

    // --- PRIVATE VARIABLES ---
    private List<string> availableLocations = new List<string>(); // Tự động lấy từ deliveryZones
    private OrderInfo currentOrder;
    private List<OrderInfo> upcomingOrders = new List<OrderInfo>();

    public bool isAppOnline = false;
    private bool isOrderActive = false;
    private float totalEarnings = 0f;
    private int completedOrdersCount = 0; // Đếm số đơn đã xong
    private int deliveryStep = 0; // 0: Rảnh, 1: Đi lấy, 2: Đi giao

    void Start()
    {
        // 1. Tự động lấy tên địa điểm từ List GameObject (Dev không cần nhập tay tên nữa)
        UpdateLocationData();

        // 2. Load dữ liệu phụ
        LoadHardcodedData();

        // 3. Setup Nút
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

        // 4. Ẩn UI phụ
        if (notificationPanel) notificationPanel.SetActive(false);
        SetAppStatus(false);
    }

    // --- HÀM TỰ ĐỘNG CẬP NHẬT LIST ĐỊA ĐIỂM ---
    void UpdateLocationData()
    {
        // 1. Kiểm tra an toàn: Khởi tạo List nếu nó bị null (Tránh crash)
        if (deliveryZones == null) deliveryZones = new List<Transform>();
        if (availableLocations == null) availableLocations = new List<string>();

        availableLocations.Clear();

        foreach (Transform zone in deliveryZones)
        {
            // Kiểm tra zone có tồn tại không (tránh trường hợp kéo vào rồi lỡ tay xóa mất GameObject)
            if (zone != null)
            {
                // Thêm script Trigger vào các địa điểm nểu chưa có
                if (zone.GetComponent<LocationTrigger>() == null)
                {
                    zone.gameObject.AddComponent<LocationTrigger>();
                }

                // Đảm bảo có Collider 2D (Vì xe bạn dùng Physics 2D)
                if (zone.GetComponent<Collider2D>() == null)
                {
                    BoxCollider2D box = zone.gameObject.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(5, 5); // Vùng va chạm 5x5
                }

                // Lấy tên GameObject làm tên địa chỉ
                availableLocations.Add(zone.name);
            }
        }
    }

    void LoadHardcodedData()
    {
        if (availableNames == null || availableNames.Count == 0)
            availableNames = new List<string> { "Nguyễn Văn A", "Trần Thị B", "Lê Văn C" };
        if (availableMessages == null || availableMessages.Count == 0)
            availableMessages = new List<string> { "Giao nhanh nhé!", "Gọi khi đến nơi." };
    }

    // --- LOGIC TRIGGER (GỌI TỪ SCRIPT LocationTrigger) ---
    public void CheckLocationTrigger(string zoneName)
    {
        if (!isAppOnline || !isOrderActive) return;

        Debug.Log("Xe đã đi vào vùng: " + zoneName);

        // Kiểm tra logic
        if (deliveryStep == 1) // Đang đi lấy hàng
        {
            if (zoneName == currentOrder.pickupLocation)
            {
                ArrivedAtPickup();
            }
        }
        else if (deliveryStep == 2) // Đang đi giao hàng
        {
            if (zoneName == currentOrder.dropoffLocation)
            {
                ArrivedAtDropoff();
            }
        }
    }

    public void ArrivedAtPickup()
    {
        deliveryStep = 2;
        ShowNotification($"Đã lấy món tại:\n{currentOrder.pickupLocation}\nHãy đi giao ngay!");
        // Update UI để báo người chơi đi giao
        if (currentOrderInfoText)
            currentOrderInfoText.text = $"<b>{currentOrder.customerName}</b>\n<color=yellow>ĐANG GIAO ĐẾN:</color>\n{currentOrder.dropoffLocation}";
    }

    public void ArrivedAtDropoff()
    {
        CompleteOrder();
    }

    void CompleteOrder()
    {
        totalEarnings += currentOrder.price;
        completedOrdersCount++; // Tăng số đơn hoàn thành

        // Show thông báo tiền
        ShowNotification($"Đơn hàng hoàn tất!\n+{currentOrder.price:N0}đ");

        isOrderActive = false;
        deliveryStep = 0;

        ResetActionButton();
        if (minimapPanel) minimapPanel.SetActive(false);
        if (messagePanel) messagePanel.SetActive(false);

        // Đẩy đơn mới
        currentOrder = upcomingOrders[0];
        upcomingOrders[0] = upcomingOrders[1];
        upcomingOrders[1] = CreateRandomOrder();
        UpdateUI();
    }

    // --- UI THÔNG BÁO (POPUP) ---
    void ShowNotification(string content)
    {
        StartCoroutine(NotificationRoutine(content));
    }

    IEnumerator NotificationRoutine(string content)
    {
        if (notificationPanel && notificationText)
        {
            notificationText.text = content;
            notificationPanel.SetActive(true);
            yield return new WaitForSeconds(3.0f); // Hiện trong 3 giây
            notificationPanel.SetActive(false);
        }
    }

    // --- LOGIC CƠ BẢN (ON/OFF, BUTTONS...) ---
    public void TogglePower() { SetAppStatus(!isAppOnline); }

    public void SetAppStatus(bool status)
    {
        isAppOnline = status;
        if (isAppOnline)
        {
            ResetActionButton();
            GenerateInitialOrders();
            UpdateUI();
        }
        else
        {
            ResetActionButton();
            isOrderActive = false;
            deliveryStep = 0;
            upcomingOrders.Clear();
            currentOrder = null;
            ClearUI();
            if (messagePanel) messagePanel.SetActive(false);
            if (minimapPanel) minimapPanel.SetActive(false);
        }
    }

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
        if (statsText) statsText.text = "0 đơn";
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
        if (availableNames.Count > 0) newOrder.customerName = availableNames[Random.Range(0, availableNames.Count)];

        // Lấy địa điểm từ list đã tự động cập nhật
        if (availableLocations.Count > 0)
        {
            newOrder.pickupLocation = availableLocations[Random.Range(0, availableLocations.Count)];
            string dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
            int safety = 0;
            while (dropLoc == newOrder.pickupLocation && availableLocations.Count > 1 && safety < 50)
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

    void OnActionButtonClick()
    {
        if (!isAppOnline) return;
        if (!isOrderActive)
        {
            isOrderActive = true;
            deliveryStep = 1;
            if (actionButtonText) actionButtonText.text = "Cancel Order";
            if (actionButton) actionButton.GetComponent<Image>().color = Color.red;
            if (minimapPanel) minimapPanel.SetActive(true);
            ShowNotification("Đã nhận đơn!\nHãy đến điểm lấy hàng.");
        }
        else
        {
            isOrderActive = false;
            deliveryStep = 0;
            ResetActionButton();
            if (minimapPanel) minimapPanel.SetActive(false);
            if (messagePanel) messagePanel.SetActive(false);
            currentOrder = CreateRandomOrder();
            UpdateUI();
            ShowNotification("Đã hủy đơn hàng!");
        }
    }

    void OnMessageButtonClick()
    {
        if (!isAppOnline || currentOrder == null) return;
        if (messagePanel)
        {
            bool newState = !messagePanel.activeSelf;
            messagePanel.SetActive(newState);
            if (newState && messageContentText)
                messageContentText.text = $"<color=yellow>{currentOrder.customerName}:</color>\n{currentOrder.messageContent}";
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
            if (upcoming1Info) upcoming1Info.text = $"{upcomingOrders[0].price:N0}đ - {upcomingOrders[0].distanceKm}km";
            if (upcoming2Info) upcoming2Info.text = $"{upcomingOrders[1].price:N0}đ - {upcomingOrders[1].distanceKm}km";
        }

        // Cập nhật UI Tiền & Thống kê
        if (earningsText) earningsText.text = $"{totalEarnings:N0}";
        if (statsText) statsText.text = $"{completedOrdersCount} đơn";
    }

    // Cheat để test
    [ContextMenu("Cheat: Hoàn Thành Đơn")]
    public void TestComplete() { if (isAppOnline && isOrderActive) CompleteOrder(); }
}