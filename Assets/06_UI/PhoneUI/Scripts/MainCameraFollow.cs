using UnityEngine;

public class MainCameraFollow : MonoBehaviour
{
    public Transform playerTarget; // Kéo Player vào đây
    public float cameraZ = -8f;   // Độ sâu của Camera (giữ cố định)

    void LateUpdate()
    {
        if (playerTarget != null)
        {
            // Lấy vị trí hiện tại của xe/người chơi
            Vector3 targetPos = playerTarget.position;

            // Cập nhật vị trí Camera:
            // X = X của Player
            // Y = Y của Player (Thay đổi quan trọng cho game 2D)
            // Z = Giá trị cố định (để Camera luôn lùi về sau nhìn thấy Player)
            transform.position = new Vector3(targetPos.x, targetPos.y, cameraZ);
        }
    }
}