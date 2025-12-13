using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraFit : MonoBehaviour
{
    public Tilemap targetTilemap; // Kéo Tilemap vào đây

    void Start()
    {
        if (targetTilemap == null) return;

        // 1. Nén bounds lại để đảm bảo tính toán chính xác vùng có tile
        targetTilemap.CompressBounds();

        // 2. Lấy thông tin bao quanh (Bounds) của Tilemap
        Bounds bounds = targetTilemap.localBounds;

        // 3. Di chuyển Camera vào đúng tâm của Map
        // Giữ nguyên trục Z của camera (-10) để không bị mất hình
        transform.position = new Vector3(bounds.center.x, bounds.center.y, transform.position.z);

        // 4. Tính toán Size để vừa khít
        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = bounds.size.x / bounds.size.y;

        if (screenRatio >= targetRatio)
        {
            // Màn hình bè hơn Map => Chỉnh theo chiều CAO của Map
            Camera.main.orthographicSize = bounds.size.y / 2f;
        }
        else
        {
            // Màn hình dựng đứng hơn Map => Chỉnh theo chiều RỘNG của Map
            float differenceInSize = targetRatio / screenRatio;
            Camera.main.orthographicSize = bounds.size.y / 2f * differenceInSize;
        }
    }
}