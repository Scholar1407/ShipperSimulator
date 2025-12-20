using UnityEngine;

public class GasPump : MonoBehaviour
{
    private bool isPlayerNearby = false;
    private FuelController vehicleFuel;

    void Update()
    {
        // Kiểm tra phím F để mở UI
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F))
        {
            if (GasStationUIManager.Instance != null && vehicleFuel != null)
            {
                GasStationUIManager.Instance.OpenGasStationUI(vehicleFuel);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // DÒNG NÀY ĐỂ KIỂM TRA: Xem vật gì đang chạm vào cây xăng
        Debug.Log("Va chạm với: " + other.name + " | Tag: " + other.tag);

        // Kiểm tra: Nếu là Player HOẶC là Xe
        if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
        {
            // Tìm bình xăng trên chính đối tượng đó hoặc con của nó
            FuelController foundFuel = other.GetComponent<FuelController>();
            if (foundFuel == null) foundFuel = other.GetComponentInChildren<FuelController>();

            if (foundFuel != null)
            {
                isPlayerNearby = true;
                vehicleFuel = foundFuel;
                Debug.Log("✅ Đã kết nối vòi bơm. Bấm F để đổ xăng.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
        {
            isPlayerNearby = false;
            vehicleFuel = null;
            
            if (GasStationUIManager.Instance != null)
            {
                GasStationUIManager.Instance.CloseGasStationUI();
            }
            Debug.Log("❌ Đã rời khỏi cây xăng.");
        }
    }
}