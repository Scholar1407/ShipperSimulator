using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarketItemUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI infoText;
    public Button buyButton;

    private ConsumableItemSO itemData;

    public void Setup(ConsumableItemSO data)
    {
        itemData = data;
        iconImage.sprite = data.icon;
        nameText.text = data.itemName;
        infoText.text = $"{data.price}đ | +{data.hpAmount}HP | +{data.hungerAmount}No";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(BuyItem);
    }

    void BuyItem()
    {
        if (MoneyManager.Instance != null && MoneyManager.Instance.SpendMoney(itemData.price))
        {
            if (StatSystem.Instance != null)
            {
                StatSystem.Instance.currentHP += itemData.hpAmount;
                StatSystem.Instance.currentHunger += itemData.hungerAmount;
                
                StatSystem.Instance.currentHP = Mathf.Min(StatSystem.Instance.currentHP, StatSystem.Instance.maxHP);
                StatSystem.Instance.currentHunger = Mathf.Min(StatSystem.Instance.currentHunger, 100f);
            }
            Debug.Log($"Đã mua và ăn {itemData.itemName}!");
        }
        else
        {
            Debug.Log("Không đủ tiền mua món này!");
        }
    }
}