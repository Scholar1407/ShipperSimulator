using UnityEngine;

public class VehicleTrigger : MonoBehaviour
{
    [Header("Components")]
    [Tooltip("Kéo đối tượng có script VehicleController vào đây")]
    public VehicleController vehicle;

    private bool playerIsNearby = false;
    private PlayerController playerRef;


    void Update()
    {
        if (playerIsNearby && Input.GetKeyDown(KeyCode.E) && playerRef != null && !playerRef.isRidingVehicle)
        {
            playerRef.AttemptToggleVehicle(vehicle);
        }
        else if (playerRef != null && playerRef.isRidingVehicle && Input.GetKeyDown(KeyCode.E))
        {
            playerRef.AttemptToggleVehicle(vehicle);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerRef = other.GetComponent<PlayerController>();
            if (playerRef != null)
            {
                playerIsNearby = true;
                Debug.Log("Gần xe: Nhấn E để lên xe.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D Other)
    {
        if (Other.CompareTag("Player"))
        {
            playerIsNearby = false;
            playerRef = null;
        }
    }
}

