using UnityEngine;
using TMPro; 

public class HistoryRowUI : MonoBehaviour
{
    [Header("Các ô Text trong dòng này")]
    public TextMeshProUGUI txtRoute;  // A -> B
    public TextMeshProUGUI txtPrice;  // +15,000đ
    public TextMeshProUGUI txtStatus; // Done


    public void SetData(DeliveryLog log)
    {
        
        gameObject.SetActive(true);

        txtRoute.text = $"{log.PickupLocation} -> {log.DeliveryLocation}";
        txtPrice.text = log.Price.ToString("N0") + "đ";

        if (log.Status == DeliveryStatus.Completed)
        {
            txtStatus.text = "Xong";
            txtStatus.color = Color.green;
        }
        else if (log.Status == DeliveryStatus.Declined)
        {
            txtStatus.text = "Hủy";
            txtStatus.color = Color.red;
        }
        else 
        {
            txtStatus.text = "Running";
            txtStatus.color = Color.yellow;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}