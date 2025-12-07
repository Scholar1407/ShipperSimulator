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
    public string foodName;
}

public class ShipperAppController : MonoBehaviour
{
    [Header("--- HỆ THỐNG CHỈ ĐƯỜNG (MỚI) ---")]
    public MinimapNavigation navigationSystem;

    [Header("--- QUẢN LÝ VỊ TRÍ ---")]
    public List<Transform> deliveryZones;

    [Header("--- DATA CONFIG ---")]
    public List<string> availableNames;
    public List<string> availableMessages;
    public List<string> availableFoods;

    [Header("--- SETTINGS ---")]
    public Vector2 priceRange = new Vector2(15000, 100000);
    public Vector2 distanceRange = new Vector2(5.0f, 50.0f);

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

    [Header("--- UI THỐNG KÊ ---")]
    public TMP_Text statsText;

    [Header("--- UI THÔNG BÁO ---")]
    public GameObject notificationPanel;
    public TMP_Text notificationText;

    // --- PRIVATE VARIABLES ---
    private List<string> availableLocations = new List<string>();
    private OrderInfo currentOrder;
    private List<OrderInfo> upcomingOrders = new List<OrderInfo>();

    public bool isAppOnline = false;
    private bool isOrderActive = false;
    private int completedOrdersCount = 0;
    private int deliveryStep = 0;

    void Start()
    {
        UpdateLocationData();
        LoadHardcodedData();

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

        if (notificationPanel) notificationPanel.SetActive(false);

        // Tắt chỉ đường lúc đầu
        if (navigationSystem) navigationSystem.StopNavigation();
   
        SetAppStatus(false);
    }

    void UpdateLocationData()
    {
        if (deliveryZones == null) deliveryZones = new List<Transform>();
        if (availableLocations == null) availableLocations = new List<string>();
        availableLocations.Clear();

        foreach (Transform zone in deliveryZones)
        {
            if (zone != null)
            {
                if (zone.GetComponent<LocationTrigger>() == null) zone.gameObject.AddComponent<LocationTrigger>();
                if (zone.GetComponent<Collider2D>() == null)
                {
                    BoxCollider2D box = zone.gameObject.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(5, 5);
                }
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
        if (availableFoods == null || availableFoods.Count == 0)
            availableFoods = new List<string> { "Bánh Mì", "Phở Bò", "Cơm Tấm", "Trà Sữa", "Pizza" };
    }

    public void CheckLocationTrigger(string zoneName)
    {
        if (!isAppOnline || !isOrderActive) return;
        if (deliveryStep == 1 && zoneName == currentOrder.pickupLocation) ArrivedAtPickup();
        else if (deliveryStep == 2 && zoneName == currentOrder.dropoffLocation) ArrivedAtDropoff();
    }

    // --- HÀM TÌM VỊ TRÍ ĐỂ CHỈ ĐƯỜNG ---
    Transform FindLocationTransform(string name)
    {
        foreach (Transform t in deliveryZones)
        {
            if (t.name == name) return t;
        }
        return null;
    }

    public void ArrivedAtPickup()
    {
        deliveryStep = 2;
        ShowNotification($"Đã lấy món: {currentOrder.foodName}\nHãy đi giao ngay!");

        // CẬP NHẬT CHỈ ĐƯỜNG: Trỏ đến điểm Giao
        if (navigationSystem) navigationSystem.SetDestination(FindLocationTransform(currentOrder.dropoffLocation));

        UpdateUI();
    }

    public void ArrivedAtDropoff()
    {
        CompleteOrder();
    }

    // --- HÀM XỬ LÝ CHUYỂN ĐỔI ĐƠN HÀNG (QUAN TRỌNG) ---
    // Hàm này đảm bảo lấy đơn từ Upcoming lên Current, giữ đúng quy trình
    void NextOrder()
    {
        if (upcomingOrders.Count > 0)
        {
            // 1. Lấy đơn đầu tiên trong hàng đợi đưa lên làm Current
            currentOrder = upcomingOrders[0];

            // 2. Xóa đơn vừa lấy ra khỏi danh sách chờ
            upcomingOrders.RemoveAt(0);

            // 3. Tạo một đơn random mới bù vào cuối danh sách chờ
            upcomingOrders.Add(CreateRandomOrder());
        }
        else
        {
            // Fallback nếu list rỗng (hiếm khi xảy ra)
            currentOrder = CreateRandomOrder();
            upcomingOrders.Add(CreateRandomOrder());
            upcomingOrders.Add(CreateRandomOrder());
        }
    }

    void CompleteOrder()
    {
        if (MoneyManager.Instance != null)
        {
            MoneyManager.Instance.AddMoney(currentOrder.price);
        }

        completedOrdersCount++;
        ShowNotification($"Đơn hàng hoàn tất!");

        isOrderActive = false;
        deliveryStep = 0;

        ResetActionButton();
        if (minimapPanel) minimapPanel.SetActive(false);
        if (messagePanel) messagePanel.SetActive(false);

        // TẮT CHỈ ĐƯỜNG
        if (navigationSystem) navigationSystem.StopNavigation();

        // Gọi hàm NextOrder để đẩy đơn chờ lên
        NextOrder();

        UpdateUI();
    }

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
            yield return new WaitForSeconds(3.0f);
            notificationPanel.SetActive(false);
        }
    }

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

            // TẮT CHỈ ĐƯỜNG
            if (navigationSystem) navigationSystem.StopNavigation();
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
        if (statsText) statsText.text = "0";
    }

    void GenerateInitialOrders()
    {
        currentOrder = CreateRandomOrder();
        upcomingOrders.Clear();
        upcomingOrders.Add(CreateRandomOrder());
        upcomingOrders.Add(CreateRandomOrder());
    }

    OrderInfo CreateRandomOrder()
    {
        OrderInfo newOrder = new OrderInfo();
        if (availableNames.Count > 0) newOrder.customerName = availableNames[Random.Range(0, availableNames.Count)];

        if (availableFoods.Count > 0)
            newOrder.foodName = availableFoods[Random.Range(0, availableFoods.Count)];
        else
            newOrder.foodName = "Đồ ăn nhanh";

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

            // CẬP NHẬT CHỈ ĐƯỜNG: Trỏ đến điểm Lấy
            if (navigationSystem) navigationSystem.SetDestination(FindLocationTransform(currentOrder.pickupLocation));

            UpdateUI();
        }
        else
        {
            // HỦY ĐƠN HÀNG
            isOrderActive = false;
            deliveryStep = 0;
            ResetActionButton();
            if (minimapPanel) minimapPanel.SetActive(false);
            if (messagePanel) messagePanel.SetActive(false);

            if (navigationSystem) navigationSystem.StopNavigation();

            NextOrder();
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

        if (currentOrderInfoText)
        {
            string statusLine = "";
            if (isOrderActive)
            {
                if (deliveryStep == 1) statusLine = $"<color=yellow>Đang đi lấy: {currentOrder.pickupLocation}</color>";
                else if (deliveryStep == 2) statusLine = $"<color=green>Đang đi giao: {currentOrder.dropoffLocation}</color>";
            }

            currentOrderInfoText.text =
                $"<b>{currentOrder.customerName}</b>\n" +
                $"Món: {currentOrder.foodName}\n" +
                $"P: {currentOrder.pickupLocation}\n" +
                $"D: {currentOrder.dropoffLocation}\n" +
                $"{currentOrder.distanceKm}km - <color=#FF0000>{currentOrder.price:N0}đ</color>";
        }

        if (currentPickupText) currentPickupText.text = "";
        if (currentDropoffText) currentDropoffText.text = "";

        if (upcomingOrders.Count >= 2)
        {
            if (upcoming1Info) upcoming1Info.text = $"{upcomingOrders[0].distanceKm}km - {upcomingOrders[0].price:N0}đ";
            if (upcoming2Info) upcoming2Info.text = $"{upcomingOrders[1].distanceKm}km - {upcomingOrders[1].price:N0}đ";
        }

        if (statsText) statsText.text = $"{completedOrdersCount}";
    }

    [ContextMenu("Cheat: Hoàn Thành Đơn")]
    public void TestComplete() { if (isAppOnline && isOrderActive) CompleteOrder(); }
}