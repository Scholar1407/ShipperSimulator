using Unity.VisualScripting;
using UnityEngine;

public class PanelToggler : MonoBehaviour
{
    // Kéo và thả Panel UI vào đây.
    public GameObject targetPanel;
    public GameObject PhoneUI;
    public GameObject MessagePanel;

    // Biến lưu trữ component Animator trên Panel
    private Animator panelAnimator;

    // Chỉ định phím tắt (ví dụ: KeyCode.P cho phím P)
    public KeyCode toggleKey = KeyCode.P;

    private const string IsOpenParam = "IsOpen";

    void Start()
    {
        PhoneUI.SetActive(false);

        // Lấy component Animator từ Panel
        if (targetPanel != null)
        {
            panelAnimator = targetPanel.GetComponent<Animator>();
        }

        if (panelAnimator == null)
        {
            Debug.LogError("Panel không có component Animator hoặc Target Panel chưa được gán.");
        }
    }

    void Update()
    {

        // Kiểm tra phím tắt và gọi hàm TogglePanel()
        if (Input.GetKeyDown(toggleKey) && panelAnimator != null)
        {
            TogglePanel();
        }
    }

    // HÀM PUBLIC MỚI DÀNH CHO BUTTON
    // Vì là public, nó có thể được gọi bởi sự kiện OnClick() của Button.
    public void TogglePanel()
    {
        if (panelAnimator == null)
        {
            // Tránh lỗi nếu Animator bị thiếu
            Debug.LogError("Không thể toggle Panel vì Animator bị thiếu.");
            return;
        }

        PhoneUI.SetActive(true);
        MessagePanel.SetActive(false);

        // 1. Lấy trạng thái hiện tại (ví dụ: đang mở hay đang đóng)
        bool currentStatus = panelAnimator.GetBool(IsOpenParam);

        // 2. Đảo ngược trạng thái
        panelAnimator.SetBool(IsOpenParam, !currentStatus);

        // Bạn cũng có thể thêm logic âm thanh hoặc hiệu ứng khác tại đây

    }
}