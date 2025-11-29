using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;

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
    public TMP_Text currentOrderInfoText;
    [Tooltip("Text hiển thị địa chỉ Pickup ở Current Order")]
    public TMP_Text currentPickupText;
    [Tooltip("Text hiển thị địa chỉ Dropoff ở Current Order")]
    public TMP_Text currentDropoffText;

    [Tooltip("Button hình tin nhắn")]
    public Button messageButton;
    [Tooltip("Panel hiển thị tin nhắn bên cạnh điện thoại")]
    public GameObject messagePanel;
    [Tooltip("Text hiển thị nội dung tin nhắn")]
    public TMP_Text messageContentText;

    [Tooltip("Nút Chấp nhận đơn hàng")]
    public Button actionButton; // Nút Accept/Cancel
    public TMP_Text actionButtonText; // Text bên trong nút

    [Tooltip("Panel Bản đồ tròn ở góc trái màn hình")]
    public GameObject minimapPanel;

    [Header("--- UPCOMING ORDERS UI ---")]
    public TMP_Text upcoming1Info;
    public TMP_Text upcoming2Info;

    [Header("--- EARNINGS & TIME ---")]
    public TMP_Text earningsText;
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
        // Kiểm tra và thêm dữ liệu mẫu để tránh lỗi nếu quên nhập trong Inspector
        ValidateData();

        // 1. Khởi tạo đơn hàng đầu tiên
        GenerateInitialOrders();

        // 2. Ẩn các UI không cần thiết
        if (messagePanel) messagePanel.SetActive(false);
        if (minimapPanel) minimapPanel.SetActive(false);

        // 3. Gắn sự kiện cho nút
        if (actionButton != null) actionButton.onClick.AddListener(OnActionButtonClick);
        if (messageButton != null) messageButton.onClick.AddListener(OnMessageButtonClick);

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

    // Hàm kiểm tra để tránh lỗi ArgumentOutOfRange ở CreateRandomOrder
    void ValidateData()
    {
        if (availableNames == null || availableNames.Count == 0) availableNames = new List<string>() { "Khách A", "Khách B" };
        if (availableLocations == null || availableLocations.Count == 0) availableLocations = new List<string>() { "Điểm A", "Điểm B" };
        if (availableMessages == null || availableMessages.Count == 0) availableMessages = new List<string>() { "Xin chào!" };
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
        // Đảm bảo list không rỗng trước khi Random
        if (availableNames.Count == 0 || availableLocations.Count == 0) return new OrderInfo();

        OrderInfo newOrder = new OrderInfo();

        // Random an toàn
        newOrder.customerName = availableNames[Random.Range(0, availableNames.Count)];
        newOrder.pickupLocation = availableLocations[Random.Range(0, availableLocations.Count)];

        // Đảm bảo điểm giao khác điểm lấy
        string dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
        // Vòng lặp chống trùng lặp (chỉ chạy nếu có ít nhất 2 địa điểm)
        int safetyCount = 0;
        while (dropLoc == newOrder.pickupLocation && availableLocations.Count > 1 && safetyCount < 10)
        {
            dropLoc = availableLocations[Random.Range(0, availableLocations.Count)];
            safetyCount++;
        }
        newOrder.dropoffLocation = dropLoc;

        newOrder.distanceKm = Mathf.Round(Random.Range(distanceRange.x, distanceRange.y) * 10f) / 10f;
        newOrder.price = Mathf.Round(Random.Range(priceRange.x, priceRange.y) / 1000f) * 1000f; // Làm tròn đơn vị nghìn

        if (availableMessages.Count > 0)
            newOrder.messageContent = availableMessages[Random.Range(0, availableMessages.Count)];
        else
            newOrder.messageContent = "Vui lòng giao nhanh!";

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
        if (actionButtonText) actionButtonText.text = "Cancel Order";
        if (actionButton) actionButton.GetComponent<Image>().color = Color.red; // Đổi màu nút sang đỏ cảnh báo

        // Hiện bản đồ
        if (minimapPanel) minimapPanel.SetActive(true);

        Debug.Log("Đã nhận đơn! Hãy đi đến: " + currentOrder.pickupLocation);
    }

    void CancelOrder()
    {
        isOrderActive = false;
        deliveryStep = 0;

        // Reset UI nút
        if (actionButtonText) actionButtonText.text = "Accept Orders";
        if (actionButton) actionButton.GetComponent<Image>().color = Color.green; // Đổi lại màu xanh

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
        if (currentOrder == null) return;

        // Cập nhật Current Order
        if (currentOrderInfoText) currentOrderInfoText.text = $"Khách: {currentOrder.customerName} - {currentOrder.distanceKm}km\nGiá: {currentOrder.price:N0}đ";
        if (currentPickupText) currentPickupText.text = "Lấy: " + currentOrder.pickupLocation;
        if (currentDropoffText) currentDropoffText.text = "Giao: " + currentOrder.dropoffLocation;

        // Cập nhật Upcoming Orders
        if (upcomingOrders.Count >= 2)
        {
            if (upcoming1Info) upcoming1Info.text = $"#{upcomingOrders[0].price:N0}đ - {upcomingOrders[0].distanceKm}km";
            if (upcoming2Info) upcoming2Info.text = $"#{upcomingOrders[1].price:N0}đ - {upcomingOrders[1].distanceKm}km";
        }

        // Cập nhật thu nhập
        if (earningsText) earningsText.text = $"{totalEarnings:N0} đ";
    }
    #endregion

    #region LOGIC GAMEPLAY (GỌI TỪ BÊN NGOÀI HOẶC COLLIDER)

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

    // --- HÀM TỰ ĐỘNG XỬ LÝ VA CHẠM (Nếu Script này gắn trên Xe/Player) ---
    private void OnTriggerEnter(Collider other)
    {
        // Nếu bạn gắn script này trực tiếp lên Xe Shipper, hàm này sẽ tự động chạy
        // Nếu script này gắn trên Canvas UI, hàm này sẽ KHÔNG chạy (bạn cần script riêng trên xe gọi sang)

        if (other.CompareTag("PickupPoint"))
        {
            ArrivedAtPickup();
        }

        if (other.CompareTag("DropoffPoint"))
        {
            ArrivedAtDropoff();
        }
    }
    // -------------------------------------------------------------------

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
        if (actionButtonText) actionButtonText.text = "Accept Orders";
        if (actionButton) actionButton.GetComponent<Image>().color = Color.green;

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
        if (earningsText) earningsText.text = "Đã chuyển khoản: " + totalEarnings.ToString("N0") + "đ";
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