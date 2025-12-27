using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [Header("Cấu hình Cổng")]
    public string sceneToLoad; 

    [Header("Loại Cổng")]
    [Tooltip("Tích nếu đây là cổng map chính -> nhà")]
    public bool isEntranceToInterior = false;

    [Tooltip("Khi từ nhà quay lại, Player sẽ đứng ở chỗ này.")]
    public Transform returnPoint; 

    [Tooltip("Tích nếu đây là TỪ trong nhà -> ra map")]
    public bool isExitToMap = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // CASE 1: ĐI VÀO (Map -> Market)
            if (isEntranceToInterior)
            {
                if (returnPoint != null)
                {
                    GlobalGameState.LastPlayerPosition = returnPoint.position;
                }
                else
                {
                    GlobalGameState.LastPlayerPosition = other.transform.position;
                }
                
                GlobalGameState.IsReturningFromInterior = false;
            }

            // CASE 2: ĐI RA (Market -> Map)
            if (isExitToMap)
            {
                GlobalGameState.IsReturningFromInterior = true;
            }

            PlayerController player = other.GetComponent<PlayerController>();
            StatSystem stats = other.GetComponent<StatSystem>(); // Giả sử bạn có script này quản lý máu/đói
            VehicleController vehicle = FindFirstObjectByType<VehicleController>(); // Tìm xe trong map

            // 2. // Tìm xe và lưu xăng
            if (vehicle != null)
            {
                GlobalGameState.LastVehiclePosition = vehicle.transform.position;
                // THÊM DÒNG NÀY:
                FuelController fuel = vehicle.GetComponent<FuelController>();
                if (fuel != null)
                {
                    GlobalGameState.SavedFuel = fuel.currentFuel;
                    GlobalGameState.IsFuelSaved = true;
                }
            }

            // . LƯU CHỈ SỐ (MÁU/ĐÓI)
            if (stats != null)
            {
                GlobalGameState.SavedHealth = stats.currentHP;
                GlobalGameState.SavedHunger = stats.currentHunger;
                GlobalGameState.IsStatsSaved = true;
            }

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}