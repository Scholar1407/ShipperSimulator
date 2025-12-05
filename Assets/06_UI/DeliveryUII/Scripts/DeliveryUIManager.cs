using UnityEngine;
using UnityEngine.UI; 
using TMPro; // QUAN TRỌNG: Thư viện để dùng TextMeshPro

public class DeliveryUIManager : MonoBehaviour
{
    public static DeliveryUIManager Instance;

    [Header("Pop-up trên đầu Player")]
    public GameObject worldSpaceCanvas; 
    public Button btnAppIcon;

    [Header("Bảng Chi tiết Đơn hàng")]
    public GameObject panelOrderDetail;
    // SỬA: Đổi từ Text sang TextMeshProUGUI
    public TextMeshProUGUI txtPickupLocation; 
    public TextMeshProUGUI txtDropoffLocation; 
    // Các cái khác (Icon, Giá tiền...) tạm bỏ qua

    [Header("Thông báo (Toast)")]
    public GameObject panelNotification;
    public TextMeshProUGUI txtNotification;
    public bool isUIOpen = false;

    private void Awake()
    {
        Instance = this;
        // Đăng ký sự kiện click cho nút App trên đầu
        if (btnAppIcon != null)
            btnAppIcon.onClick.AddListener(ShowOrderDetail);
    }

    // 1. Hiện Pop-up trên đầu khi có đơn tới (Gọi từ OrderManager)
    public void ShowNewOrderPopup()
    {
        if (worldSpaceCanvas != null) worldSpaceCanvas.SetActive(true);
    }

    // 2. Click vào Pop-up -> Hiện bảng chi tiết
    public void ShowOrderDetail()
    {
        OrderData order = OrderManager.Instance.currentActiveOrder;
        if (order == null) return;

        // Tắt nút trên đầu, hiện bảng to
        if (worldSpaceCanvas != null) worldSpaceCanvas.SetActive(false); 
        if (panelOrderDetail != null) panelOrderDetail.SetActive(true);  
        isUIOpen = true;

        // Điền dữ liệu đơn giản: Lấy ở đâu -> Giao đến đâu
        // Lưu ý: order.pickupLocation là Transform, ta cần lấy LocationPoint để lấy tên
        if (txtPickupLocation != null)
            txtPickupLocation.text = "Lấy tại: " + order.pickupLocation.GetComponent<LocationPoint>().locationName;
        
        if (txtDropoffLocation != null)
            txtDropoffLocation.text = "Giao đến: " + order.deliveryLocation.GetComponent<LocationPoint>().locationName; 
    }

    // 3. Xử lý nút Nhận
    public void OnClickAccept()
    {
        OrderManager.Instance.AcceptOrder(); // Gọi bên OrderManager để bắt đầu tính giờ
        if (panelOrderDetail != null) panelOrderDetail.SetActive(false); // Tắt bảng
        
        // Hiện thông báo (Nếu có Panel Notification)
        ShowNotification("Đã nhận đơn! Đi theo vòng tròn Vàng.");
        isUIOpen = false;
    }

    // 4. Xử lý nút Từ chối
    public void OnClickDecline()
    {
        OrderManager.Instance.DeclineOrder();
        if (panelOrderDetail != null) panelOrderDetail.SetActive(false);
        isUIOpen = false;
    }

    // 5. Hiện thông báo nhỏ (Tự tắt sau 2s)
    public void ShowNotification(string message)
    {
        if (panelNotification == null) return; // Nếu lười tạo thì code sẽ bỏ qua, không lỗi

        panelNotification.SetActive(true);
        if (txtNotification != null) txtNotification.text = message;
        
        CancelInvoke(nameof(HideNotification));
        Invoke(nameof(HideNotification), 2f);
    }

    private void HideNotification()
    {
        if (panelNotification != null) panelNotification.SetActive(false);
    }
}