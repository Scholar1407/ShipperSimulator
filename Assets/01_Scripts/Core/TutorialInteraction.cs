using UnityEngine;

public class TutorialInteraction : MonoBehaviour
{
    [Header("UI Bảng Hướng Dẫn")]
    public GameObject tutorialPanel; // Kéo cái Panel to đùng chứa chữ hướng dẫn vào đây
    public GameObject promptIcon;    // Kéo cái icon nút "E" nhỏ nhỏ vào đây (Optional)

    private bool isPlayerNearby = false;
    private bool isPanelOpen = false;

    void Start()
    {
        // Ẩn hết lúc đầu
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (promptIcon != null) promptIcon.SetActive(false);
    }

    void Update()
    {
        // Chỉ bấm được khi đứng gần
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            ToggleTutorial();
        }

        // Bấm ESC để đóng nhanh
        if (isPanelOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseTutorial();
        }
    }

    void ToggleTutorial()
    {
        isPanelOpen = !isPanelOpen;
        
        if (tutorialPanel != null) tutorialPanel.SetActive(isPanelOpen);

        Time.timeScale = isPanelOpen ? 0 : 1; 
    }
    
    void CloseTutorial()
    {
        isPanelOpen = false;
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            if (promptIcon != null) promptIcon.SetActive(true); // Hiện gợi ý "E"
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            CloseTutorial(); // Đi xa tự đóng bảng
            if (promptIcon != null) promptIcon.SetActive(false); // Ẩn gợi ý "E"
        }
    }
}