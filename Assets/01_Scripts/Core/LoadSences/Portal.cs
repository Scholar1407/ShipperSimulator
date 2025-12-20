using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [Header("Cấu hình Cổng")]
    public string sceneToLoad; 

    [Header("Loại Cổng")]
    [Tooltip("Tích nếu đây là cổng map chính -> nhà")]
    public bool isEntranceToInterior = false;

    [Tooltip("Khi từ nhà quay lại, Player sẽ đứng ở chỗ này.")]
    public Transform returnPoint; 

    [Tooltip("Tích nếu đây là TỪ trong nhà -> ra map")]
    public bool isExitToMap = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // CASE 1: ĐI VÀO (Map -> Market)
            if (isEntranceToInterior)
            {
                if (returnPoint != null)
                {
                    GlobalGameState.LastWorldPosition = returnPoint.position;
                }
                else
                {
                    GlobalGameState.LastWorldPosition = other.transform.position;
                }
                
                GlobalGameState.IsReturningFromInterior = false;
            }

            // CASE 2: ĐI RA (Market -> Map)
            if (isExitToMap)
            {
                GlobalGameState.IsReturningFromInterior = true;
            }

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}