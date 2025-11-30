using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MapController : MonoBehaviour
{
    public static MapController Instance { get; private set; }

    [Header("Current Map")]
    [Tooltip("Tên Scene/Map hiện tại.")]
    private string currentSceneName;
    private string previousSceneName;
    private Vector3 spawnPosition;

    private void Awake()
    {
        if (Instance == null)
        {
          Instance = this;
          DontDestroyOnLoad(gameObject);  
        } 
        else Destroy(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;        
    }

    
    // Xử lý khi một Scene được tải
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentSceneName = scene.name;
        // Đặt Player vào vị trí spawnPoint
        // [Logic phức tạp để tìm Player và đặt vị trí sẽ được thêm sau]
    }

    public void GoToBuilding(string sceneName, Vector3 exitPoint)
    {
        previousSceneName = currentSceneName;
        spawnPosition = exitPoint; // Lưu vị trí cửa ra
        SceneManager.LoadScene(sceneName);
    }

    public void ReturnToPreviousMap(string reason)
    {
        Debug.Log($"Thông báo: {reason}");

        string targetScene = previousSceneName;
        
        
        if (currentSceneName == "GameScene_Hutech") targetScene = "GameScene_ThuDuc";
        if (currentSceneName == "Map_ThuVien") targetScene = "GameScene_Hutech";

        SceneManager.LoadScene(targetScene);
        // [Logic đặt Player vào vị trí spawnPosition sẽ được thực hiện trong OnSceneLoaded]
    }

    public void CheckBuildingHours()
    {
        float currentTime = GameManager.Instance.timeOfDay;

        // Map Thư viện (7h sáng - 17h chiều)
        if (currentSceneName == "GameScene_ThuVien" && (currentTime >= 17f || currentTime < 7f)) 
        {
            ReturnToPreviousMap("Bạn đã bị đuổi cổ khỏi thư viện vì đã quá giờ hoạt động!");
        }
        // Map Hutech (5h sáng - 22h tối)
        else if (currentSceneName == "GameScene_Hutech" && (currentTime >= 22f || currentTime < 5f))
        {
            ReturnToPreviousMap("Bạn đã bị bảo vệ tống cổ khỏi trường");
        }
    }
}

