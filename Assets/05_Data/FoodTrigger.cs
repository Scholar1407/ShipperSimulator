using UnityEngine;

public class FoodTrigger : MonoBehaviour
{
    [Header("Dữ liệu món ăn")]
    public FoodData foodInfo;

    private bool isPlayerInRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log($"Nhấn E để mua {foodInfo.foodName} giá {foodInfo.cost}đ");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            BuyAndConsumeFood();
        }
    }

    void BuyAndConsumeFood()
    {
        // Kiểm tra từng thành phần xem cái nào thiếu
        if (foodInfo == null)
        {
            Debug.LogError("LỖI: Biến 'foodInfo' đang bị Null! Bạn chưa kéo file Data vào Inspector.");
            return;
        }

        if (MoneyManager.Instance == null)
        {
            Debug.LogError("LỖI: Không tìm thấy 'MoneyManager'! Bạn chưa tạo GameObject _GameManager?");
            return;
        }

        if (StatSystem.Instance == null)
        {
            Debug.LogError("LỖI: Không tìm thấy 'StatSystem'! Bạn chưa gắn script vào Xe?");
            return;
        }

        // 1. Trừ tiền (Gọi MoneyManager)
        if (MoneyManager.Instance.SpendMoney(foodInfo.cost))
        {
            // 2. Ăn (Gọi StatSystem)
            // Lưu ý: StatSystem của bạn dùng float cho restore, nên truyền trực tiếp
            StatSystem.Instance.ConsumeFood(foodInfo.hungerRecover, foodInfo.healthyRecover);

            // 3. (Tùy chọn) Bắn event thông báo nếu cần thiết, 
            // nhưng MoneyManager đã bắn event MoneyChanged rồi nên ở đây ko cần bắn lại.

            Debug.Log($"Đã ăn {foodInfo.foodName}. Ngon tuyệt!");
        }
        else
        {
            Debug.Log("Không đủ tiền mua đồ ăn!");
        }
    }
}