using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MinimapNavigation : MonoBehaviour
{
    [Header("Cài đặt")]
    public Transform playerTransform; // Kéo chiếc xe vào đây
    public float lineWidth = 1.0f;    // Độ dày của đường chỉ dẫn
    public Color lineColor = Color.yellow; // Màu của đường

    private Transform currentTarget;
    private LineRenderer lineRenderer;

    void Awake()
    {
        // Setup Line Renderer
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default")); // Dùng shader mặc định để luôn sáng
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        // Mặc định tắt
        lineRenderer.enabled = false;

        // Đặt Sorting Layer cao lên để không bị đường che mất
        lineRenderer.sortingOrder = 10;
    }

    void Update()
    {
        if (currentTarget != null && lineRenderer.enabled)
        {
            if (playerTransform != null)
            {
                // Điểm đầu là xe
                lineRenderer.SetPosition(0, playerTransform.position);
                // Điểm cuối là đích đến
                lineRenderer.SetPosition(1, currentTarget.position);
            }
        }
    }

    // Hàm gọi từ ShipperAppController
    public void SetDestination(Transform target)
    {
        if (target != null)
        {
            currentTarget = target;
            lineRenderer.enabled = true;
        }
    }

    public void StopNavigation()
    {
        currentTarget = null;
        lineRenderer.enabled = false;
    }
}