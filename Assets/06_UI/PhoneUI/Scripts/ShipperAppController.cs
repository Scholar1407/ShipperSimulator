using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class OrderInfo
{
    public string customerName;
    public string pickupLocation;
    public string dropoffLocation;
    public float distanceKm;
    public float price;
    public string messageContent; // Mỗi đơn hàng sẽ đi kèm 1 tin nhắn random
}

public class ShipperAppController : MonoBehaviour
{
    [Header("--- DATA CONFIG (Cấu hình dữ liệu) ---")]
    public List<string> availableNames;
    public List<string> availableLocations;
    public List<string> availableMessages;
    public Vector2 priceRange = new Vector2(15000, 50000); // Giá từ 15k đến 50k
    public Vector2 distanceRange = new Vector2(1.0f, 20.0f); // 1km đến 20km

    [Header("--- UI REFERENCES (Kéo thả UI vào đây) ---")]
    [Tooltip("Text hiển thị tên khách và giá tiền ở Current Order")]
    public Text currentOrderInfoText;
    [Tooltip("Text hiển thị địa chỉ Pickup ở Current Order")]
    public Text currentPickupText;
    [Tooltip("Text hiển thị địa chỉ Dropoff ở Current Order")]
    public Text currentDropoffText;

    [Tooltip("Button hình tin nhắn")]
    public Button messageButton;
    [Tooltip("Panel hiển thị tin nhắn bên cạnh điện thoại")]
    public GameObject messagePanel;
    [Tooltip("Text hiển thị nội dung tin nhắn")]
    public Text messageContentText;

    [Tooltip("Nút Chấp nhận đơn hàng")]
    public Button actionButton; // Nút Accept/Cancel
    public Text actionButtonText; // Text bên trong nút

    [Tooltip("Panel Bản đồ tròn ở góc trái màn hình")]
    public GameObject minimapPanel;

    [Header("--- UPCOMING ORDERS UI ---")]
    public Text upcoming1Info;
    public Text upcoming2Info;

    [Header("--- EARNINGS & TIME ---")]
    public Text earningsText;
    public float gameDayDurationMinutes = 20f;

    // --- PRIVATE VARIABLES ---
    private OrderInfo currentOrder;
    private List<OrderInfo> upcomingOrders = new List<OrderInfo>();
    private bool isOrderActive = false;
    private float totalEarnings = 0f;
    private float dayTimer = 0f;
    private bool isDayEnded = false;

    // Trạng thái đơn hàng: 0=Chưa nhận, 1=Đã nhận(đang đi lấy), 2=Đã lấy(đang đi giao)
    private int deliveryStep = 0;

    void Start()
    {
        // 1. Khởi tạo đơn hàng đầu tiên
        GenerateInitialOrders();

        // 2. Ẩn các UI không cần thiết
        if (messagePanel) messagePanel.SetActive(false);
        if (minimapPanel) minimapPanel.SetActive(false);

        // 3. Gắn sự kiện cho nút
        actionButton.onClick.AddListener(OnActionButtonClick);
        messageButton.onClick.AddListener(OnMessageButtonClick);

        UpdateUI();
    }

    void Update()
    {
        if (!isDayEnded)
        {
            // Tính thời gian ngày (20 phút)
            dayTimer += Time.deltaTime;
            if (dayTimer >= gameDayDurationMinutes * 60)
            {
                EndDay();
            }
        }
    }

    #region LOGIC TẠO ĐƠN HÀNG
    void GenerateInitialOrders()
    {
        // Tạo đơn hiện tại
        currentOrder = CreateRandomOrder();
        // Tạo 2 đơn chờ
        upcomingOrders.Add(CreateRandomOrder());
        upcomingOrders.Add(CreateRandomOrder());
    }

    OrderInfo CreateRandomOrder()
    {
        OrderInfo newOrder = new OrderInfo();
        newOrder.customerName = availableNames[Random.Range(0, availableNames.Count)];
        newOrder.pickupLocation = availableLocations[Random.Range(0, availableLocations.Count)];

        // Đảm bảo điểm giao khác điểm lấy
        string dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
        while (dropLoc == newOrder.pickupLocation && availableLocations.Count > 1)
        {
            dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
        }
        newOrder.dropoffLocation = dropLoc;

        newOrder.distanceKm = Mathf.Round(Random.Range(distanceRange.x, distanceRange.y) * 20f) / 20f;
        newOrder.price = Mathf.Round(Random.Range(priceRange.x, priceRange.y) / 1000f) * 1000f; // Làm tròn đơn vị nghìn
        newOrder.messageContent = availableMessages[Random.Range(0, availableMessages.Count)];

        return newOrder;
    }
    #endregion

    #region LOGIC UI & BUTTONS
    void OnActionButtonClick()
    {
        if (isDayEnded) return;

        if (!isOrderActive)
        {
            // --- CHẤP NHẬN ĐƠN ---
            AcceptOrder();
        }
        else
        {
            // --- HỦY ĐƠN ---
            // (Chỉ hủy được khi chưa hoàn thành, ở đây ta làm đơn giản là nút này đổi thành Cancel)
            CancelOrder();
        }
    }

    void AcceptOrder()
    {
        isOrderActive = true;
        deliveryStep = 1; // Bắt đầu đi lấy hàng

        // Đổi text nút
        actionButtonText.text = "Cancel Order";
        actionButton.GetComponent<Image>().color = Color.red; // Đổi màu nút sang đỏ cảnh báo

        // Hiện bản đồ
        if (minimapPanel) minimapPanel.SetActive(true);

        Debug.Log("Đã nhận đơn! Hãy đi đến: " + currentOrder.pickupLocation);
    }

    void CancelOrder()
    {
        isOrderActive = false;
        deliveryStep = 0;

        // Reset UI nút
        actionButtonText.text = "Accept Orders";
        actionButton.GetComponent<Image>().color = Color.green; // Đổi lại màu xanh

        // Ẩn bản đồ
        if (minimapPanel) minimapPanel.SetActive(false);
        // Ẩn tin nhắn nếu đang mở
        if (messagePanel) messagePanel.SetActive(false);

        Debug.Log("Đã hủy đơn hàng!");

        // Tùy chọn: Khi hủy đơn thì có load đơn mới luôn không? 
        // Nếu muốn phạt người chơi thì giữ nguyên đơn cũ, nếu muốn đổi đơn thì gọi NextOrder()
    }

    void OnMessageButtonClick()
    {
        // Toggle hiển thị tin nhắn
        if (messagePanel)
        {
            bool isActive = !messagePanel.activeSelf;
            messagePanel.SetActive(isActive);

            if (isActive)
            {
                messageContentText.text = currentOrder.customerName + ": " + currentOrder.messageContent;
            }
        }
    }

    void UpdateUI()
    {
        // Cập nhật Current Order
        currentOrderInfoText.text = $"Khách: {currentOrder.customerName} - {currentOrder.distanceKm}km\nGiá: {currentOrder.price:N0}đ";
        currentPickupText.text = "Lấy: " + currentOrder.pickupLocation;
        currentDropoffText.text = "Giao: " + currentOrder.dropoffLocation;

        // Cập nhật Upcoming Orders
        upcoming1Info.text = $"#{upcomingOrders[0].price:N0}đ - {upcomingOrders[0].distanceKm}km";
        upcoming2Info.text = $"#{upcomingOrders[1].price:N0}đ - {upcomingOrders[1].distanceKm}km";

        // Cập nhật thu nhập
        earningsText.text = $"{totalEarnings:N0} đ";
    }
    #endregion

    #region LOGIC GAMEPLAY (GỌI TỪ BÊN NGOÀI)

    // Hàm này gọi khi người chơi chạm vào điểm Pickup
    public void ArrivedAtPickup()
    {
        if (isOrderActive && deliveryStep == 1)
        {
            deliveryStep = 2; // Chuyển sang đi giao
            Debug.Log("Đã lấy món ăn! Đang đi giao đến: " + currentOrder.dropoffLocation);
            // Có thể cập nhật UI map tại đây để trỏ sang điểm giao
        }
    }

    // Hàm này gọi khi người chơi chạm vào điểm Dropoff
    public void ArrivedAtDropoff()
    {
        if (isOrderActive && deliveryStep == 2)
        {
            CompleteOrder();
        }
    }

    void CompleteOrder()
    {
        // 1. Cộng tiền
        totalEarnings += currentOrder.price;
        Debug.Log("Hoàn thành đơn! Nhận được: " + currentOrder.price);

        // 2. Reset trạng thái
        isOrderActive = false;
        deliveryStep = 0;

        // 3. Ẩn bản đồ
        if (minimapPanel) minimapPanel.SetActive(false);
        if (messagePanel) messagePanel.SetActive(false);

        // 4. Reset nút bấm
        actionButtonText.text = "Accept Orders";
        actionButton.GetComponent<Image>().color = Color.green;

        // 5. Đẩy đơn hàng tiếp theo lên (Queue Logic)
        NextOrder();
    }

    void NextOrder()
    {
        // Đơn hiện tại = Đơn chờ 1
        currentOrder = upcomingOrders[0];
        // Đơn chờ 1 = Đơn chờ 2
        upcomingOrders[0] = upcomingOrders[1];
        // Đơn chờ 2 = Random mới
        upcomingOrders[1] = CreateRandomOrder();

        UpdateUI();
    }

    void EndDay()
    {
        isDayEnded = true;
        Debug.Log("Hết ngày làm việc! Tổng thu nhập được chuyển khoản: " + totalEarnings);
        earningsText.text = "Đã chuyển khoản: " + totalEarnings.ToString("N0") + "đ";
        // Có thể hiện Popup tổng kết ngày tại đây
    }

    // --- CHEAT / DEBUG (Dùng để test trên máy tính) ---
    [ContextMenu("Test Finish Order")]
    public void TestFinishOrder()
    {
        if (isOrderActive) CompleteOrder();
    }
    #endregion
}

    void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("PickupPoint"))
    {
        // Tìm script quản lý app và báo đã đến nơi
        FindObjectOfType<ShipperAppController>().ArrivedAtPickup();
    }
    
    if (other.CompareTag("DropoffPoint"))
{
    FindObjectOfType<ShipperAppController>().ArrivedAtDropoff();
    }
}