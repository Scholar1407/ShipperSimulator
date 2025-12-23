using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PlayerSpawner : MonoBehaviour
{
    [Header("Điểm xuất hiện mặc định")]
    [Tooltip("Kéo EntryPoint của Scene này vào đây. Nếu không phải là 'Quay lại từ nhà', Player sẽ luôn đứng ở đây.")]
    public Transform defaultSpawnPoint; 

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject vehicle = GameObject.FindGameObjectWithTag("Vehicle");

        if (player == null) return;

        if (vehicle != null && GlobalGameState.IsReturningFromInterior)
        {
            vehicle.transform.position = GlobalGameState.LastVehiclePosition; // Đặt xe về chỗ cũ
        }

        // KIỂM TRA: Có phải đang từ trong nhà chuira không?
        if (GlobalGameState.IsReturningFromInterior)
        {
            // Có -> Dùng tọa độ đã lưu trong GlobalGameState (Chính là tọa độ ReturnPoint bên Portal)
            player.transform.position = GlobalGameState.LastPlayerPosition;
            
            // Reset cờ
            GlobalGameState.IsReturningFromInterior = false;
            Debug.Log("Player spawned at Return Point (Saved Position)");
        }
        else
        {
            // Không (Mới chơi, hoặc mới vào Market) -> Dùng Default Spawn Point của Scene Manager
            if (defaultSpawnPoint != null)
            {
                player.transform.position = defaultSpawnPoint.position;
                Debug.Log("Player spawned at Default EntryPoint");
            }
        }

        // --- KHÔI PHỤC CHỈ SỐ (MÁU/ĐÓI) ---
        if (player != null && GlobalGameState.IsStatsSaved)
        {
            StatSystem stats = player.GetComponent<StatSystem>();
            if (stats != null)
            {
                stats.currentHP = GlobalGameState.SavedHealth;
                stats.currentHunger = GlobalGameState.SavedHunger;
            }
        }
    }
}   