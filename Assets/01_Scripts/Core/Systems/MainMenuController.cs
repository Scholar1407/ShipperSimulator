using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Cấu hình Scene")]
    public string gameplaySceneName = "GamePlay"; // Đảm bảo trùng với tên Scene Map chính

    public void ContinueGame()
    {
        // Chỉ đơn giản là Load Scene. 
        // PlayerSpawner và MoneyManager sẽ tự động đọc dữ liệu cũ.
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void NewGame()
    {
        Debug.Log("Khởi tạo Game mới...");

        // 1. Xóa toàn bộ dữ liệu vị trí, xăng, stats trong PlayerPrefs
        PlayerPrefs.DeleteAll();

        // 2. Reset Database thông qua Manager
        if (DatabaseManager.Instance != null)
        {
            DatabaseManager.Instance.ResetDatabase();
        }

        // 3. Đảm bảo các cờ chuyển cảnh được reset
        GlobalGameState.IsReturningFromInterior = false;
        GlobalGameState.IsStatsSaved = false;
        GlobalGameState.IsFuelSaved = false;

        // 4. Vào game
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Debug.Log("🚪 Thoát ứng dụng.");
        Application.Quit(); // Chỉ hoạt động khi đã Build .exe
    }
}
