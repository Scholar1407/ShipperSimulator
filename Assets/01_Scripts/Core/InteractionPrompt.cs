using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    [Header("UI")]
    public GameObject promptObject; // Kéo cái GameObject chứa ảnh phím (E/F) vào đây
    
    [Header("Cấu hình")]
    [Tooltip("Ai sẽ kích hoạt cái này? Player hay Vehicle?")]
    public string targetTag = "Player"; 

    private void Start()
    {
        // Mặc định ẩn đi khi game bắt đầu
        if (promptObject != null) promptObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra đúng đối tượng (Ví dụ: Cây xăng thì chỉ hiện khi Xe đi vào)
        if (other.CompareTag(targetTag))
        {
            if (promptObject != null) promptObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            if (promptObject != null) promptObject.SetActive(false);
        }
    }
}