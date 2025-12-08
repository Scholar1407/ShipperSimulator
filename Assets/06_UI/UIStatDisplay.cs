using UnityEngine;
using UnityEngine.UI;

public class UIStatDisplay : MonoBehaviour
{
    [Header("DẠNG THANH (IMAGE FILLED)")]
    // Kéo cái Image "Fill" (Màu đỏ/Cam) vào đây
    public Image hpBarImage;
    public Image hungerBarImage;

    [Header("DẠNG SLIDER (CŨ)")]
    // Nếu bạn vẫn muốn dùng Slider thì kéo vào đây, ko dùng thì để trống
    public Slider hpSlider;
    public Slider hungerSlider;

    // Text hiển thị số (Tùy chọn)
    public Text hpText;

    void Update()
    {
        if (StatSystem.Instance != null)
        {
            // Tính phần trăm (Từ 0 đến 1)
            float hpPercent = StatSystem.Instance.currentHP / StatSystem.Instance.maxHP;
            float hungerPercent = StatSystem.Instance.currentHunger / 100f; // Giả sử Max đói là 100

            // --- CẬP NHẬT CHO CÁCH 2 (IMAGE FILLED) ---
            if (hpBarImage != null)
                hpBarImage.fillAmount = hpPercent;

            if (hungerBarImage != null)
                hungerBarImage.fillAmount = hungerPercent;

            // --- CẬP NHẬT CHO CÁCH 1 (SLIDER CŨ) ---
            if (hpSlider != null)
                hpSlider.value = StatSystem.Instance.currentHP;

            if (hungerSlider != null)
                hungerSlider.value = StatSystem.Instance.currentHunger;

            // Cập nhật Text số
            if (hpText) hpText.text = $"{Mathf.Ceil(StatSystem.Instance.currentHP)}/{StatSystem.Instance.maxHP}";
        }
    }
}