using UnityEngine;

public class Pedestrian : MonoBehaviour
{
    [Header("Cấu hình Di chuyển")]
    public float moveSpeed = 1.4f;
    public Waypoint currentTarget; 

    [Header("Cảm biến va chạm")]
    public float detectionDistance = 0.5f;
    public LayerMask obstacleLayer; 
    private bool isStopped = false;

    void Update()
    {
        if (currentTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        CheckForObstacles();
        if (isStopped)
        {
             Debug.Log("NPC đứng yên do: Đang bị chặn đường!"); 
             return;
        }
        MoveToWaypoint();
    }

    void MoveToWaypoint()
    {
        // 1. Di chuyển
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.transform.position, moveSpeed * Time.deltaTime);
        
        // 2. Xử lý Hướng Xoay & Lật (Logic 2 Hướng)
        Vector3 direction = currentTarget.transform.position - transform.position;
        if (Mathf.Abs(direction.x) > 0.1f)
        {
            // Xử lý Lật (Flip)
            Vector3 scale = transform.localScale;
            if (direction.x > 0) scale.x = Mathf.Abs(scale.x); // Đi Phải -> Scale Dương
            else scale.x = -Mathf.Abs(scale.x); // Đi Trái -> Scale Âm
            transform.localScale = scale;
        }

        if (Vector2.Distance(transform.position, currentTarget.transform.position) < 0.5f)
        {
            // Nếu có điểm tiếp theo -> Đi tiếp
            if (currentTarget.nextWaypoint != null)
                currentTarget = currentTarget.nextWaypoint;
            else Destroy(gameObject); // Hết đường tự hủy
        }
    }   

    void CheckForObstacles()
    {
        // NPC chỉ cần tránh Player, không cần tránh NPC khác (cho đi xuyên qua nhau cũng được cho đỡ kẹt)
        Vector2 rayDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        Vector2 startPos = (Vector2)transform.position + rayDirection;
        RaycastHit2D hit = Physics2D.Raycast(startPos, rayDirection, detectionDistance, obstacleLayer);
        Debug.DrawRay(startPos, rayDirection * detectionDistance, hit.collider != null ? Color.red : Color.green);

        isStopped = hit.collider != null;
    }
}
