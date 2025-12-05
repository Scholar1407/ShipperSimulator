using UnityEngine;

public class LocationPoint : MonoBehaviour
{
    public string locationName;

    public void OawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
