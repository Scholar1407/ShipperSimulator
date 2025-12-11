using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MinimapController : MonoBehaviour
{
    [Header("Cài đặt Follow")]
    public Transform playerTransform;
    public Camera minimapCamera;
    public float cameraHeight = -10f;

    [Header("Cài đặt Chỉ đường")]
    public LineRenderer lineRenderer;
    public Color pathColor = Color.yellow;
    public float pathWidth = 0.5f;

    [Header("Cài đặt Phím tắt")]
    public KeyCode toggleKey = KeyCode.M;
    public GameObject minimapUI;
    public GameObject minimap_broder;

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

        SetMinimapState(isMinimapVisible);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleMinimap();
        }
    }

    private void LateUpdate()
    {
        if (!isMinimapVisible) return;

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

    private void SetMinimapState(bool isVisible)
    {
        if (minimapUI != null) minimapUI.SetActive(isVisible);
        if (minimap_broder != null) minimap_broder.SetActive(isVisible);
        if (minimapCamera != null) minimapCamera.enabled = isVisible;
        if (!isVisible) lineRenderer.enabled = false;
    }

    // --- HÀM SỬA LỖI LOGIC ---
    private void HandleNavigationLine()
    {
        if (OrderManager.Instance != null &&
            OrderManager.Instance.isAccepted &&
            OrderManager.Instance.currentActiveOrder != null)
        {
            Transform target = null;
            OrderData order = OrderManager.Instance.currentActiveOrder;

            // --- SỬA ĐỔI QUAN TRỌNG TẠI ĐÂY ---
            // Thay vì kiểm tra pickupLocation != null, ta kiểm tra biến hasPickedUp của OrderManager

            if (!OrderManager.Instance.hasPickedUp)
            {
                // Chưa lấy hàng -> Vẽ đường đến điểm Lấy
                target = order.pickupLocation;
            }
            else
            {
                // Đã lấy hàng -> Vẽ đường đến điểm Giao
                target = order.deliveryLocation;
            }

            if (target != null)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, playerTransform.position);
                lineRenderer.SetPosition(1, target.position);
            }
            else
            {
                lineRenderer.enabled = false;
            }
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}