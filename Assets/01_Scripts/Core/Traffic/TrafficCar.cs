using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    [Header("Cấu hình Di chuyển")]
    public float moveSpeed = 3f;
    public Waypoint currentTarget; 

    [Header("Cảm biến va chạm")]
    public float detectionDistance = 15.0f;

    [Tooltip("Khoảng cách từ tâm xe đến mũi xe (nơi bắt đầu bắn tia)")]
    public float raycastStartOffset = 0.8f;
    
    public LayerMask obstacleLayer; 
    private bool isStopped = false;

    void Update()
    {
        if (currentTarget == null)
        {
            Debug.Log("Xe đứng yên do: Không có mục tiêu (Null)"); 
            return;
        }

        CheckForObstacles();
        if (isStopped)
        {
             Debug.Log("Xe đứng yên do: Đang bị chặn đường!"); 
             return;
        }
        MoveToWaypoint();
    }

    void MoveToWaypoint()
    {
        // 1. Di chuyển
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.transform.position, moveSpeed * Time.deltaTime);

        // 2. Xử lý Hướng Xoay & Lật (Logic 4 Hướng)
        Vector3 direction = currentTarget.transform.position - transform.position;

        // Nếu xe gần như đứng yên thì không xoay gì cả
        if (direction.sqrMagnitude < 0.001f) return;

        // So sánh xem xe đang đi Ngang nhiều hơn hay đi Dọc nhiều hơn
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // --- TRƯỜNG HỢP ĐI NGANG (X > Y) ---
            // Reset góc xoay về 0 (để xe nằm ngang)
            transform.rotation = Quaternion.Euler(0, 0, 0);

            // Xử lý Lật (Flip)
            Vector3 scale = transform.localScale;
            if (direction.x > 0)
                scale.x = Mathf.Abs(scale.x); // Đi Phải -> Scale Dương
            else
                scale.x = -Mathf.Abs(scale.x); // Đi Trái -> Scale Âm
            
            transform.localScale = scale;
        }
        else
        {
            // --- TRƯỜNG HỢP ĐI DỌC ---
            // Reset Scale về dương (không lật)
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;

            // Xử lý Xoay (Rotate)
            if (direction.y > 0)
            {
                // Đi Lên -> Xoay mũi lên trời (90 độ)
                transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            else
            {
                // Đi Xuống -> Xoay mũi xuống đất (-90 độ)
                transform.rotation = Quaternion.Euler(0, 0, -90);
            }

        if (Vector2.Distance(transform.position, currentTarget.transform.position) < 0.1f)
        {
            // Nếu có điểm tiếp theo -> Đi tiếp
            if (currentTarget.nextWaypoint != null)
            {
                currentTarget = currentTarget.nextWaypoint;
            }
            else
            {
                Destroy(gameObject); // Hết đường tự hủy
            }
        }
        }

        // 3. Chuyển điểm
        if (Vector2.Distance(transform.position, currentTarget.transform.position) < 0.1f)
        {
            currentTarget = currentTarget.nextWaypoint;
        }
    }   

    void CheckForObstacles()
    {
        Vector2 rayDirection = Vector2.right; // Mặc định phải   
        
        // Nếu đang xoay 90 độ (Lên)
        if (transform.rotation.eulerAngles.z > 80 && transform.rotation.eulerAngles.z < 100) 
            rayDirection = Vector2.up;
        // Nếu đang xoay 270/-90 độ (Xuống)
        else if (transform.rotation.eulerAngles.z > 260 || transform.rotation.eulerAngles.z < -80) 
            rayDirection = Vector2.down;
        // Nếu đang lật (Trái)
        else if (transform.localScale.x < 0) 
            rayDirection = Vector2.left;

        Vector2 startPos = (Vector2)transform.position + (rayDirection * raycastStartOffset);
        RaycastHit2D hit = Physics2D.Raycast(startPos, rayDirection, detectionDistance, obstacleLayer);
        Debug.DrawRay(startPos, rayDirection * detectionDistance, hit.collider != null ? Color.red : Color.green);
 
        isStopped = hit.collider != null;
    }
}