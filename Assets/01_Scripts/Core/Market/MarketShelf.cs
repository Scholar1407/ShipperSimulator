using UnityEngine;
using System.Collections.Generic;

public class MarketShelf : MonoBehaviour
{
    [Header("Danh sách vật phẩm bán tại kệ này")]
    public List<ConsumableItemSO> shelfItems; 

    private bool isPlayerNearby = false;

    private void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (MarketUIManager.Instance != null)
            {
                MarketUIManager.Instance.OpenMarketUI(shelfItems);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            Debug.Log("Bấm E để xem hàng trên kệ.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (MarketUIManager.Instance != null) MarketUIManager.Instance.CloseMarketUI();
        }
    }
}