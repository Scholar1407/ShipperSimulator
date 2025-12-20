using UnityEngine;

public class VehicleTrigg : MonoBehaviour
{
    [Header("Components")]
    public VehicleControl vehicle;

    private bool playerIsNearby = false;
    // SỬA: Đổi tên cho đúng với file PlayerControl.cs
    private PlayerControl playerRef;

    void Awake()
    {
        if (vehicle == null)
        {
            vehicle = GetComponentInParent<VehicleControl>();
        }
    }

    void Update()
    {
        if (playerIsNearby && Input.GetKeyDown(KeyCode.E) && playerRef != null)
        {
            if (playerRef.isRidingVehicle)
            {
                playerRef.AttemptToggleVehicle(vehicle);
                return;
            }
            else
            {
                playerRef.AttemptToggleVehicle(vehicle);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerRef = other.GetComponent<PlayerControl>();
            if (playerRef != null)
            {
                playerIsNearby = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D Other)
    {
        if (Other.CompareTag("Player"))
        {
            if (playerRef != null && !playerRef.isRidingVehicle)
            {
                playerIsNearby = false;
                playerRef = null;
            }
        }
    }
}