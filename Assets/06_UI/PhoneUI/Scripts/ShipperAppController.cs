using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class OrderInfo
{
    public float price;
}

public class ShipperAppController : MonoBehaviour
{
    public Button actionButton;
    public TMP_Text actionButtonText;

    void Start()
    {
        SetAppStatus(false);
    }

    public void TogglePower() { SetAppStatus(!OrderManager.Instance.isOnline); }

    public void SetAppStatus(bool status)
    {
        OrderManager.Instance.isOnline = status;
    }
}