using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [Header("Điểm tiếp theo xe sẽ đi tới")]
    public Waypoint nextWaypoint;

    [Header("Cấu hình hiển thị")]
    public float gizmoRadius = 0.3f;
    public Color gizmoColor = Color.cyan;
    public Color lineColor = Color.yellow;

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);

        if (nextWaypoint != null)
        {
            Gizmos.color = lineColor;
            Gizmos.DrawLine(transform.position, nextWaypoint.transform.position);
        }
    }
}