using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MinimapController : MonoBehaviour
{
    [Header("Cài đặt Follow")]
    public Transform playerTransform; // Kéo Player vào đây
    public Camera minimapCamera;      // Kéo Camera Minimap vào đây
    public float cameraHeight = -10f; // Độ cao Z

    [Header("Cài đặt Chỉ đường")]
    public LineRenderer lineRenderer;
    public Color pathColor = Color.yellow;
    public float pathWidth = 0.5f;

    [Header("Cài đặt Phím tắt")]
    public KeyCode toggleKey = KeyCode.M; // Phím tắt mặc định là M
    public GameObject minimapUI;          // Kéo cái khung tròn UI (MinimapMask) vào đây
    public GameObject minimap_broder;     // Kéo cái viền Minimap vào đây

    private bool isMinimapVisible = true;

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.startWidth = pathWidth;
        lineRenderer.endWidth = pathWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = pathColor;
        lineRenderer.endColor = pathColor;
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;

        lineRenderer.sortingLayerName = "Default";
        lineRenderer.sortingOrder = 10;

        // Đảm bảo trạng thái ban đầu cho cả UI và Border
        SetMinimapState(isMinimapVisible);
    }

    private void Update()
    {
        // Kiểm tra phím tắt
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMinimap();
        }
    }

    private void LateUpdate()
    {
        if (!isMinimapVisible) return; // Nếu tắt map thì không cần update camera

        if (playerTransform != null && minimapCamera != null)
        {
            Vector3 newCamPos = playerTransform.position;
            newCamPos.z = cameraHeight;
            minimapCamera.transform.position = newCamPos;
        }

        HandleNavigationLine();
    }

    private void ToggleMinimap()
    {
        isMinimapVisible = !isMinimapVisible;
        SetMinimapState(isMinimapVisible);
    }

    // Hàm phụ trợ để bật/tắt đồng bộ mọi thứ
    private void SetMinimapState(bool isVisible)
    {
        // 1. Bật/Tắt UI Mask
        if (minimapUI != null)
        {
            minimapUI.SetActive(isVisible);
        }

        // 2. Bật/Tắt Viền (Border) - Mới thêm vào
        if (minimap_broder != null)
        {
            minimap_broder.SetActive(isVisible);
        }

        // 3. Bật/Tắt Camera (để tiết kiệm hiệu năng khi không dùng)
        if (minimapCamera != null)
        {
            minimapCamera.enabled = isVisible;
        }

        // 4. Tắt đường chỉ dẫn nếu map tắt
        if (!isVisible)
        {
            lineRenderer.enabled = false;
        }
    }

    private void HandleNavigationLine()
    {
        if (OrderManager.Instance != null &&
            OrderManager.Instance.isAccepted &&
            OrderManager.Instance.currentActiveOrder != null)
        {
            Transform target = null;
            OrderData order = OrderManager.Instance.currentActiveOrder;

            if (order.pickupLocation != null) target = order.pickupLocation;
            else if (order.deliveryLocation != null) target = order.deliveryLocation;

            if (target != null)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, playerTransform.position);
                lineRenderer.SetPosition(1, target.position);
            }
            else lineRenderer.enabled = false;
        }
        else lineRenderer.enabled = false;
    }
}