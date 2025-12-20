using UnityEngine;

public class VehicleTrigger : MonoBehaviour
{
    [Header("Components")]
    [Tooltip("Kéo đối tượng có script VehicleController vào đây")]
    public VehicleController vehicle;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // Báo cho Player biết: "Tôi là cái xe, tôi đang ở cạnh bạn"
                player.SetNearbyVehicle(vehicle);
                Debug.Log("Gần xe: Nhấn E để lên xe.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // Báo cho Player biết: "Bạn đi xa rồi, quên tôi đi"
                player.SetNearbyVehicle(null);
            }
        }
    }
}

