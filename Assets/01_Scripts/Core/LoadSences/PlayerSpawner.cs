using UnityEngine;
using UnityEngine.SceneManagement; // Thêm thư viện này để lấy tên Scene

public class PlayerSpawner : MonoBehaviour
{
    [Header("Điểm xuất hiện mặc định")]
    public Transform defaultSpawnPoint; 

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject vehicle = GameObject.FindGameObjectWithTag("Vehicle");
        if (player == null) return;

        // Lấy tên Scene hiện tại để phân biệt Map chính và Nội thất
        string currentSceneName = SceneManager.GetActiveScene().name;

        // --- ƯU TIÊN 1: QUAY LẠI MAP CHÍNH TỪ NỘI THẤT (GlobalGameState) ---
        // Logic này chỉ chạy khi bạn vừa bước ra khỏi cửa Siêu thị
        // --- LUÔN KHÔI PHỤC CHỈ SỐ NẾU CÓ DỮ LIỆU TẠM (Bất kể scene nào) ---
        if (GlobalGameState.IsStatsSaved)
        {
            RestoreStatsFromMemory(player);
            Debug.Log("Đã khôi phục Máu/Đói từ GlobalGameState.");
        }
        
        // Tương tự cho Xe và Xăng
        if (vehicle != null && GlobalGameState.IsFuelSaved)
        {
            FuelController fuel = vehicle.GetComponent<FuelController>();
            if (fuel != null) fuel.currentFuel = GlobalGameState.SavedFuel;
            Debug.Log("Đã khôi phục Xăng từ GlobalGameState.");
        }

        // --- XỬ LÝ VỊ TRÍ (Giữ nguyên logic phân cấp của bạn) ---
        if (GlobalGameState.IsReturningFromInterior)
        {
            player.transform.position = GlobalGameState.LastPlayerPosition;
            if (vehicle != null) vehicle.transform.position = GlobalGameState.LastVehiclePosition;
            GlobalGameState.IsReturningFromInterior = false;
            return;
        }

        // --- ƯU TIÊN 2: LOAD GAME TỪ FILE LƯU (PlayerPrefs) ---
        // CHỈ LOAD KHI ĐANG Ở MAP CHÍNH. Nếu ở Siêu thị, bỏ qua bước này
        if (currentSceneName == "GamePlay" && PlayerPrefs.HasKey("HasSavedPosition"))
        {
            LoadFromSaveFile(player, vehicle);
            Debug.Log("Đã load dữ liệu từ Save File tại Map chính.");
            return;
        }

        // --- ƯU TIÊN 3: XUẤT HIỆN MẶC ĐỊNH (New Game hoặc Vào Siêu thị) ---
        // Nếu không thuộc 2 trường hợp trên, dùng điểm spawn đặt sẵn trong Scene
        if (defaultSpawnPoint != null)
        {
            player.transform.position = defaultSpawnPoint.position;
            Debug.Log("uất hiện tại vị trí mặc định của Scene.");
        }
    }

    // Tách các hàm xử lý để code sạch và dễ quản lý
    private void RestoreStatsFromMemory(GameObject player)
    {
        if (GlobalGameState.IsStatsSaved)
        {
            StatSystem stats = player.GetComponent<StatSystem>();
            if (stats != null)
            {
                stats.currentHP = GlobalGameState.SavedHealth;
                stats.currentHunger = GlobalGameState.SavedHunger;
            }
        }
    }

    private void LoadFromSaveFile(GameObject player, GameObject vehicle)
    {
        // Load Player
        float x = PlayerPrefs.GetFloat("Save_PosX", player.transform.position.x);
        float y = PlayerPrefs.GetFloat("Save_PosY", player.transform.position.y);
        float z = PlayerPrefs.GetFloat("Save_PosZ", player.transform.position.z);
        player.transform.position = new Vector3(x, y, z);

        // Load Vehicle & Fuel
        if (vehicle != null && PlayerPrefs.HasKey("Save_CarX"))
        {
            float cx = PlayerPrefs.GetFloat("Save_CarX", vehicle.transform.position.x);
            float cy = PlayerPrefs.GetFloat("Save_CarY", vehicle.transform.position.y);
            vehicle.transform.position = new Vector3(cx, cy, vehicle.transform.position.z);
            
            FuelController fuel = vehicle.GetComponent<FuelController>();
            if (fuel != null && PlayerPrefs.HasKey("Save_Fuel"))
                fuel.currentFuel = PlayerPrefs.GetFloat("Save_Fuel");
        }

        // Load Stats
        if (StatSystem.Instance != null && PlayerPrefs.HasKey("Save_HP"))
        {
            StatSystem.Instance.currentHP = PlayerPrefs.GetFloat("Save_HP");
            StatSystem.Instance.currentHunger = PlayerPrefs.GetFloat("Save_Hunger");
        }
    }
}