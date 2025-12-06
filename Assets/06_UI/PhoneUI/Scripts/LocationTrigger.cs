using UnityEngine;

public class LocationTrigger : MonoBehaviour
{
    // Script này sẽ gắn vào các địa điểm (GameObject) trên bản đồ
    // PHIÊN BẢN: 2D PHYSICS (Dành cho game 2D Top-Down)

    private ShipperAppController appController;

    void Start()
    {
        // Tìm script quản lý App (Dùng FindFirstObjectByType để tránh cảnh báo Obsolete)
        appController = Object.FindFirstObjectByType<ShipperAppController>();
    }

    // --- QUAN TRỌNG: SỬ DỤNG HÀM VA CHẠM 2D ---
    // 1. Tên hàm phải là OnTriggerEnter2D (có số 2D)
    // 2. Tham số truyền vào phải là Collider2D (có số 2D)
    void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem vật va chạm có phải là Xe của người chơi không
        // Yêu cầu: GameObject của xe phải có Tag là "Player"
        if (other.CompareTag("Player"))
        {
            if (appController != null)
            {
                // Gửi thông báo về cho App Controller
                appController.CheckLocationTrigger(gameObject.name);

                // In log ra Console để bạn biết là nó đã hoạt động
                Debug.Log($"[2D Trigger] Xe đã đi vào vùng: {gameObject.name}");
            }
        }
    }
}