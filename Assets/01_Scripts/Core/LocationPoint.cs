using UnityEngine;

public class LocationPoint : MonoBehaviour
{
    public string locationName;

    [Header("Visual")]
    public SpriteRenderer visualCircle;
    public Color pickupColor = Color.yellow;
    public Color deliveryColor = Color.green;

    private void Awake()
    {
        if (visualCircle != null) visualCircle.enabled = false; 
    }

    public void ShowVisual(bool isPickup)
    {
        if (visualCircle == null)
        {
            Debug.LogError($"LỖI TO: Điểm {gameObject.name} chưa kéo Visual (SpriteRenderer) vào script LocationPoint!");
            return;
        }

        visualCircle.enabled = true;

        visualCircle.color = isPickup ? pickupColor : deliveryColor;
        Debug.Log($"Đã bật vòng tròn cho {locationName}. Màu: {(isPickup ? "Vàng (Lấy)" : "Xanh (Giao)")}");
    }

    public void HideVisual()
    {
        if (visualCircle != null) visualCircle.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Vehicle"))
        {
            OrderManager.Instance.checkLocationArrival(this);
        }
    }
}
