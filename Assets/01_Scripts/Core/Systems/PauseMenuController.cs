using UnityEngine;
using UnityEngine.SceneManagement; // Để dùng lệnh Load Scene (cho nút Quit/Main Menu)
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI; // Kéo cái Panel Menu vào đây
    public GameObject settingsPanel;  
    // public Button resumeButton;
    // public Button saveButton;
    // public Button quitButton;
    // public Button exitToDesktopButton; // (Optional) Nút thoát hẳn game
    
    [Header("Thông báo")]
    public GameObject saveSuccessText;

    public static bool IsPaused = false;

    void Start()
    {
        // Đảm bảo menu tắt khi mới vào game
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        
        // if (resumeButton) resumeButton.onClick.AddListener(ResumeGame);
        // if (saveButton) saveButton.onClick.AddListener(SaveGame);
        // if (quitButton) quitButton.onClick.AddListener(QuitToMainMenu);
        // if (exitToDesktopButton) exitToDesktopButton.onClick.AddListener(QuitToDesktop);
    }

    void Update()
    {
        // Nhấn ESC để bật/tắt
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) ResumeGame();
            else PauseGame();
        }
    }

    // --- CÁC HÀM CHỨC NĂNG ---

    public void ResumeGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (saveSuccessText != null) saveSuccessText.SetActive(false);

        Time.timeScale = 1f; // Thời gian chạy lại bình thường
        IsPaused = false;

        if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = false;

        // Mẹo: Nếu bạn muốn ẩn chuột khi chơi và hiện chuột khi Pause
        // Cursor.lockState = CursorLockMode.Locked; 
        // Cursor.visible = false;
    }

    void PauseGame()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;
        IsPaused = true;

        if (DeliveryUIManager.Instance != null) DeliveryUIManager.Instance.isUIOpen = true;
        // Hiện chuột để bấm menu
        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;
    }

    public void SaveGame()
    {
        Debug.Log("💾 Đang lưu game...");
        
        // 1. LƯU TIỀN & UY TÍN (Vào Database)
        if (MoneyManager.Instance != null && DatabaseManager.Instance != null)
        {
            var currentMoney = MoneyManager.Instance.GetCurrentMoney();
            DatabaseManager.Instance.UpdateMoneyInDB(currentMoney);
        }

        // 2. LƯU CHỈ SỐ STATS (Vào PlayerPrefs)
        if (StatSystem.Instance != null)
        {
            PlayerPrefs.SetFloat("Save_HP", StatSystem.Instance.currentHP);
            PlayerPrefs.SetFloat("Save_Hunger", StatSystem.Instance.currentHunger);
        }

        // 3. LƯU VỊ TRÍ (Chỉ lưu khi ở Map Chính để tránh lỗi load vào hư không)
        if (SceneManager.GetActiveScene().name == "GamePlay")
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerPrefs.SetFloat("Save_PosX", player.transform.position.x);
                PlayerPrefs.SetFloat("Save_PosY", player.transform.position.y);
                PlayerPrefs.SetFloat("Save_PosZ", player.transform.position.z);
                PlayerPrefs.SetInt("HasSavedPosition", 1); // Cờ đánh dấu đã có dữ liệu
            }

            // Lưu vị trí Xe
            GameObject vehicle = GameObject.FindGameObjectWithTag("Vehicle");
            if (vehicle != null)
            {
                PlayerPrefs.SetFloat("Save_CarX", vehicle.transform.position.x);
                PlayerPrefs.SetFloat("Save_CarY", vehicle.transform.position.y);
                PlayerPrefs.SetInt("HasSavedCar", 1);

                // 4. LƯU XĂNG
                FuelController fuel = vehicle.GetComponent<FuelController>();
                if (fuel != null)
                {
                    PlayerPrefs.SetFloat("Save_Fuel", fuel.currentFuel);
                }
            }
        }
        else
        {
            Debug.Log("⚠️ Đang ở trong nhà/siêu thị, không lưu vị trí để tránh lỗi kẹt map.");
        }

        // if (MoneyManager.Instance != null)
        // {
        //     PlayerPrefs.SetFloat("SavedMoney", MoneyManager.Instance.GetCurrentMoney());
        // }

        // if (StatSystem.Instance != null)
        // {
        //     PlayerPrefs.SetFloat("SavedHP", StatSystem.Instance.currentHP);
        //     PlayerPrefs.SetFloat("SavedHunger", StatSystem.Instance.currentHunger);
        // }

        PlayerPrefs.Save();
        Debug.Log("Game Saved!");

        if (saveSuccessText != null)
        {
            saveSuccessText.SetActive(true);
            Invoke("HideSaveText", 2f); 
        }
    }

    void HideSaveText()
    {
        if (saveSuccessText != null) saveSuccessText.SetActive(false);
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

    public void QuitToMainMenu()
    {
        // Quan trọng: Phải trả lại TimeScale = 1 trước khi chuyển scene
        Time.timeScale = 1f; 
        IsPaused = false;
    
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitToDesktop()
    {
        Debug.Log("🚪 Đang thoát game...");
        Application.Quit();
    }
}