using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    [Header("Thành phần kết nối")]
    public Animator lightAnimator;
    public BoxCollider2D stopCollider;

    // Định nghĩa trạng thái (để bên Manager gọi cho dễ)
    public enum LightState { Green = 0, Yellow = 1, Red = 2 }

    // Hàm này sẽ được "Sếp" (Manager) gọi
    public void SetState(LightState state)
    {
        // 1. Cập nhật Visual (Animator)
        if (lightAnimator != null)
        {
            lightAnimator.SetInteger("LightState", (int)state);
        }

        // 2. Cập nhật Logic Chặn xe (Collider)
        if (stopCollider != null)
        {
            // Chỉ tắt chặn đường khi Đèn Xanh. Vàng và Đỏ đều chặn.
            stopCollider.enabled = (state != LightState.Green);
        }
    }
}