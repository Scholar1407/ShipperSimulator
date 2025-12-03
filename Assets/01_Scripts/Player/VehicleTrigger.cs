using UnityEngine;

public class VehicleTrigger : MonoBehaviour
{
    [Header("Components")]
    [Tooltip("Kéo đối tượng có script VehicleController vào đây")]
    public VehicleController vehicle;

    private bool playerIsNearby = false;
    private PlayerController player;


    void Update()
    {
        if (playerIsNearby && Input.GetKeyDown(KeyCode.E))
        {
            player.AttemptToggleVehicle(vehicle);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                playerIsNearby  = true;
                Debug.Log("Nhấn E để lên/xuống xe.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D Other)
    {
        if (Other.CompareTag("Player"))
        {
            player = null;
            playerIsNearby = false;
        }
    }
}

