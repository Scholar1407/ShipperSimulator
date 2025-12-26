using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI Panel")]
    public GameObject gameOverPanel;

    [Header("Audio")]
    public AudioSource audioSource; 
    public AudioClip deathSound;   
    

    private void Start()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnPlayerDeath += HandlePlayerDeath;
            Debug.Log("✅ Đã kết nối Event Death trong Start");
        }
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi object bị ẩn để tránh lỗi bộ nhớ
        if (EventManager.Instance != null)
        {
            EventManager.Instance.OnPlayerDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        if (gameOverPanel == null) {
            Debug.LogError("❌ Panel Game Over bị NULL trong Inspector!");
            return;
        }

        Debug.Log("🚫 [GameOverManager] Đã nhận tín hiệu Player ngỏm. Đang hiện Panel...");
    
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            // Lên nhạc
            if (audioSource != null && deathSound != null)
                audioSource.PlayOneShot(deathSound);
            
            // 1. Đóng băng thời gian
            Time.timeScale = 0; 

            // 2. Vô hiệu hóa điều khiển trực tiếp
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            if (pc != null)
            {
                pc.enabled = false; // Tắt script điều khiển nhân vật
                
                // Nếu đang trên xe, dừng xe ngay lập tức
                if (pc.isRidingVehicle)
                {
                    // Tìm Rigidbody của xe thông qua Player hoặc VehicleController
                    Rigidbody2D vehicleRb = pc.GetComponentInParent<Rigidbody2D>();
                    if (vehicleRb != null) vehicleRb.linearVelocity = Vector2.zero;
                }
            }

            // Hiện chuột để bấm nút UI
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GamePlay");
    }
}