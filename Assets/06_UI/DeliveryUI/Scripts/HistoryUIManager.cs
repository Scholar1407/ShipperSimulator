using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class HistoryUIManager : MonoBehaviour
{
    [Header("Kéo thả UI vào đây")]
    public GameObject panelHistory;
    public HistoryRowUI[] historySlots;
    
    private bool isOpen = false;

    void Update()
    {
        // Bấm TAB để bật/tắt
        if (Input.GetKeyDown(KeyCode.Tab))
        {  
            ToggleHistory();
        }
    }

    public void ToggleHistory()
    {
        isOpen = !isOpen;
        panelHistory.SetActive(isOpen);

        if (isOpen)
        {
            LoadHistory();
            Time.timeScale = 0;
            // Khóa di chuyển Player
            if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = true;
        }
        else
        {   
            Time.timeScale = 1;
            // Mở khóa di chuyển
            if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = false;
        }
    }

    void LoadHistory()
    {
        if (DatabaseManager.Instance == null) return;

        // 1. Lấy dữ liệu
        int maxSlots = historySlots.Length;
        List<DeliveryLog> logs = DatabaseManager.Instance.GetRecentHistory(maxSlots);

        // 2. Duyệt qua từng dòng UI để điền hoặc ẩn
        for (int i = 0; i < maxSlots; i++)
        {
            if (i < logs.Count)
            {
                // Có dữ liệu -> Điền vào
                historySlots[i].SetData(logs[i]);
            }
            else
            {
                // Hết dữ liệu -> Ẩn dòng này đi
                historySlots[i].Hide();
            }
        }
    }
}