using UnityEngine;
using UnityEngine.UI;

public class UIStatDisplay : MonoBehaviour
{
    [Header("Thanh chỉ số (Sliders)")]
    public Slider hpSlider;
    public Slider hungerSlider;

    // (Tùy chọn) Text hiển thị số cụ thể
    public Text hpText;
    public Text hungerText;

    void Update()
    {
        if (StatSystem.Instance != null)
        {
            // Cập nhật Slider HP
            if (hpSlider != null)
            {
                hpSlider.value = StatSystem.Instance.currentHP;
                hpSlider.maxValue = StatSystem.Instance.maxHP;
            }

            // Cập nhật Slider Hunger (Đói)
            if (hungerSlider != null)
            {
                hungerSlider.value = StatSystem.Instance.currentHunger;
                // StatSystem của leader dùng maxHP làm giới hạn cho hunger trong hàm ConsumeFood
                // Nên ta tạm dùng 100 hoặc maxHP làm max cho slider này
                hungerSlider.maxValue = 100f;
            }

            // Cập nhật Text (nếu có)
            if (hpText) hpText.text = $"{Mathf.Ceil(StatSystem.Instance.currentHP)}/{StatSystem.Instance.maxHP}";
        }
    }
}