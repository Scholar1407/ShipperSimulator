using UnityEngine;
using UnityEngine.SceneManagement; // Để dùng lệnh Load Scene (cho nút Quit/Main Menu)
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI; // Kéo cái Panel Menu vào đây
    public GameObject settingsPanel; // Kéo Panel Settings (nếu có) vào đây

    public static bool IsPaused = false;

    void Start()
    {
        // Đảm bảo menu tắt khi mới vào game
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        ResumeGame(); // Đảm bảo thời gian chạy bình thường
    }

    void Update()
    {
        // Nhấn ESC để bật/tắt
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // --- CÁC HÀM CHỨC NĂNG ---

    public void ResumeGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Time.timeScale = 1f; // Thời gian chạy lại bình thường
        IsPaused = false;

        // Mẹo: Nếu bạn muốn ẩn chuột khi chơi và hiện chuột khi Pause
        // Cursor.lockState = CursorLockMode.Locked; 
        // Cursor.visible = false;
    }

    void PauseGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);

        Time.timeScale = 0f; // ĐÓNG BĂNG THỜI GIAN
        IsPaused = true;

        // Hiện chuột để bấm menu
        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;
    }

    public void SaveGame()
    {
        // Ví dụ lưu dữ liệu cơ bản bằng PlayerPrefs
        if (MoneyManager.Instance != null)
        {
            PlayerPrefs.SetFloat("SavedMoney", MoneyManager.Instance.GetCurrentMoney());
        }

        if (StatSystem.Instance != null)
        {
            PlayerPrefs.SetFloat("SavedHP", StatSystem.Instance.currentHP);
            PlayerPrefs.SetFloat("SavedHunger", StatSystem.Instance.currentHunger);
        }

        PlayerPrefs.Save();
        Debug.Log("Game Saved!");

        // Có thể hiện thông báo nhỏ "Game Saved" tại đây
    }

    public void OpenSettings()
    {
        // Tắt menu chính, mở menu settings
        // if (pauseMenuUI != null) pauseMenuUI.SetActive(false); // Tùy chọn
        if (settingsPanel != null)
        {
            bool isActive = settingsPanel.activeSelf;
            settingsPanel.SetActive(!isActive);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit(); // Chỉ hoạt động khi Build ra file .exe
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f; // Nhớ trả lại thời gian trước khi chuyển scene
        SceneManager.LoadScene("MainMenu"); // Thay "MainMenu" bằng tên Scene của bạn
    }
}