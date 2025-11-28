using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class FadeSlideButton : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveDistance = 30f;
    public float animationTime = 0.2f;

    [Header("Transparency Settings (0-255)")]
    [Range(0, 255)] public float handleAlphaOff = 200f;
    [Range(0, 255)] public float bgAlphaOff = 165f;

    [Header("Color Settings (RGB)")]
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.gray;

    // --- PHẦN MỚI THÊM VÀO ---
    [Header("Text Settings")]
    public TMP_Text statusText;       // Kéo đối tượng Text vào đây
    public string textOn = "Online";  // Nội dung khi bật
    public string textOff = "Offline";// Nội dung khi tắt
    public Color textColorOn = Color.green; // Màu chữ khi bật
    public Color textColorOff = Color.black; // Màu chữ khi tắt
    // --------------------------

    private bool isOn = false;
    private RectTransform myRect;
    private Image myImage;
    private Image backgroundImage;
    private Coroutine animateCoroutine;

    void Start()
    {
        myRect = GetComponent<RectTransform>();
        myImage = GetComponent<Image>();

        if (transform.parent != null)
        {
            backgroundImage = transform.parent.GetComponent<Image>();
        }

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(Toggle);
        }

        SetStateImmediate(false);
    }

    public void Toggle()
    {
        isOn = !isOn;
        if (animateCoroutine != null) StopCoroutine(animateCoroutine);
        animateCoroutine = StartCoroutine(AnimateToggle(isOn));
    }

    void SetStateImmediate(bool state)
    {
        float targetX = state ? moveDistance : -moveDistance;
        myRect.anchoredPosition = new Vector2(targetX, 0);

        if (backgroundImage != null)
        {
            Color targetBgColor = state ? activeColor : inactiveColor;
            targetBgColor.a = state ? 1f : (bgAlphaOff / 255f);
            backgroundImage.color = targetBgColor;
        }

        if (myImage != null)
        {
            Color targetHandleColor = myImage.color;
            targetHandleColor.a = state ? 1f : (handleAlphaOff / 255f);
            myImage.color = targetHandleColor;
        }

        // --- CẬP NHẬT TEXT NGAY LẬP TỨC ---
        if (statusText != null)
        {
            statusText.text = state ? textOn : textOff;
            statusText.color = state ? textColorOn : textColorOff;
        }
    }

    IEnumerator AnimateToggle(bool targetState)
    {
        float timer = 0f;

        Vector2 startPos = myRect.anchoredPosition;
        Color startBgColor = backgroundImage != null ? backgroundImage.color : Color.white;
        Color startHandleColor = myImage != null ? myImage.color : Color.white;

        // Lấy màu chữ bắt đầu
        Color startTextColor = statusText != null ? statusText.color : Color.black;

        // --- ĐÍCH ĐẾN ---
        Vector2 targetPos = new Vector2(targetState ? moveDistance : -moveDistance, 0);

        Color targetBgColor = targetState ? activeColor : inactiveColor;
        targetBgColor.a = targetState ? 1f : (bgAlphaOff / 255f);

        Color targetHandleColor = myImage.color;
        targetHandleColor.a = targetState ? 1f : (handleAlphaOff / 255f);

        // Màu chữ đích
        Color targetTextColor = targetState ? textColorOn : textColorOff;

        // ĐỔI NỘI DUNG CHỮ NGAY LẬP TỨC KHI BẮT ĐẦU CHẠY
        if (statusText != null)
        {
            statusText.text = targetState ? textOn : textOff;
        }

        while (timer < animationTime)
        {
            timer += Time.deltaTime;
            float t = timer / animationTime;

            myRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);

            if (backgroundImage != null)
                backgroundImage.color = Color.Lerp(startBgColor, targetBgColor, t);

            if (myImage != null)
                myImage.color = Color.Lerp(startHandleColor, targetHandleColor, t);

            // Lerp màu chữ cho mượt
            if (statusText != null)
                statusText.color = Color.Lerp(startTextColor, targetTextColor, t);

            yield return null;
        }

        myRect.anchoredPosition = targetPos;
        if (backgroundImage != null) backgroundImage.color = targetBgColor;
        if (myImage != null) myImage.color = targetHandleColor;

        // Đảm bảo màu chữ chuẩn khi kết thúc
        if (statusText != null) statusText.color = targetTextColor;
    }
}