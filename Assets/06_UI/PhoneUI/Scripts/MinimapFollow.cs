using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform playerTarget; // Kéo chiếc xe (Player) vào đây

    void LateUpdate()
    {
        if (playerTarget != null)
        {
            // 1. Lấy vị trí hiện tại của Camera
            Vector3 newPosition = transform.position;

            // 2. Cập nhật X và Z theo người chơi (Xe đi đâu cam đi đó)
            newPosition.x = playerTarget.position.x;
            newPosition.z = playerTarget.position.z;

            // 3. Giữ nguyên độ cao Y (Không thay đổi độ cao)
            // (Nếu bạn muốn chỉnh độ cao, hãy chỉnh trực tiếp trong Scene rồi script sẽ giữ nguyên nó)

            // 4. Gán vị trí mới cho Camera
            transform.position = newPosition;

            // 5. (Tùy chọn) Nếu bạn muốn map xoay theo hướng xe quay đầu:
            // transform.rotation = Quaternion.Euler(90f, playerTarget.eulerAngles.y, 0f);
        }
    }
}