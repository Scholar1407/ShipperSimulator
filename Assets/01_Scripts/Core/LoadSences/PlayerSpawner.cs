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
        if (player == null) return;

        // KIỂM TRA: Có phải đang từ trong nhà chui ra không?
        if (GlobalGameState.IsReturningFromInterior)
        {
            // Có -> Dùng tọa độ đã lưu trong GlobalGameState (Chính là tọa độ ReturnPoint bên Portal)
            player.transform.position = GlobalGameState.LastWorldPosition;
            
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

        // Fix lỗi Camera (Nên dùng cách tìm tag hoặc type cho chắc)
        // var vcam = FindObjectOfType<Unity.Cinemachine.CinemachineCamera>();
        // if (vcam != null) vcam.Follow = player.transform;
    }
}   