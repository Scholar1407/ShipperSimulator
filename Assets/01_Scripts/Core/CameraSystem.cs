using UnityEngine;

public class CameraSystem : MonoBehaviour
{
    [Header("Camera Settings")]
    
    public Transform target;             // Đối tượng camera cần theo dõi (Player)
    public float smoothSpeed = 0.125f;   // Tốc độ làm mượt chuyển động của camera
    public Vector3 offset;               // Khoảng cách giữa camera và đối tượng theo dõi

    // Đảm bảo camera theo dõi sau khi tất cả vật lý đã được tính toán
    void LateUpdate()
    {
        if (target == null) return;

        // Vị trí mục tiêu của camera
        Vector3 desiredPosition = target.position + offset;

        // Làm mượt chuyển động của camera
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }

    // Phương thức thiết lập mục tiêu (có thể gọi từ GameManager)
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
