using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Instance tĩnh (Sigleton pattern)
    public static GameManager Instance {get; private set;}

    [Header("Game State")]
    public float timeOfDay = 7.0f; // Game bắt đầu lúc 7 giờ sáng
    public float gameSpeed = 144.0f; // 24h = 10 phút

    private void Awake()
    {
        // Thực hiện Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
    }
    
    void Update()
    {
        // Cập nhật thời gian theo giờ (3600f là số giây trong 1 giờ)
        timeOfDay += Time.deltaTime * gameSpeed / 3600f;    

        if (timeOfDay >= 24.0f)
        {
            timeOfDay -= 24.0f; // Reset qua ngày mới
            Debug.Log("Một ngày mới bắt đầu!");
        }
        
        // [Logic kiểm tra thời gian đuổi người chơi ra khỏi các map đặc biệt] thêm sau
        // Ví dụ: if (timeOfDay >= 22.0f && MapController.Instance.IsInsideBuilding("MapYTe"))
        // { 
        //     // Đuổi người chơi ra khỏi map
        // }
    }
}
