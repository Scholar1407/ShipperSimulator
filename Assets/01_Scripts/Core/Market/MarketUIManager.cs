using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MarketUIManager : MonoBehaviour
{
    public static MarketUIManager Instance;

    [Header("UI Components")]
    public GameObject marketPanel;
    public Transform contentContainer; 
    public GameObject itemPrefab; 
    
    void Awake()
    {
        Instance = this;
        marketPanel.SetActive(false);
    }

    public void OpenMarketUI(List<ConsumableItemSO> items)
    {
        marketPanel.SetActive(true);
        if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = true;

        // Xóa danh sách cũ
        foreach (Transform child in contentContainer) Destroy(child.gameObject);

        // Tạo danh sách mới
        foreach (var item in items)
        {
            GameObject obj = Instantiate(itemPrefab, contentContainer);
            obj.GetComponent<MarketItemUI>().Setup(item);
        }
    }

    public void CloseMarketUI()
    {
        marketPanel.SetActive(false);
        if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = false;
    }
}