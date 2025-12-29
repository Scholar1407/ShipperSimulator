using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class StoryCutsceneManager : MonoBehaviour
{
    [System.Serializable]
    public class StorySlide
    {
        public Sprite image;
        [TextArea(3, 10)] public string dialogue;
    }

    [Header("Dữ liệu cốt truyện")]
    public List<StorySlide> storySlides;
    public string nextSceneName = "GamePlay";

    [Header("UI References")]
    public Image displayImage;
    public TextMeshProUGUI textMesh;
    public CanvasGroup fadeGroup;

    [Header("Cấu hình Chữ chạy")]
    [Tooltip("Tốc độ hiện chữ (giây/ký tự). Càng nhỏ càng nhanh.")]
    public float typingSpeed = 0.05f;
    [Header("Cấu hình Âm thanh")]
    public AudioSource audioSource; 
    public AudioClip typingClip;    // Kéo file âm thanh gõ chữ vào đây
    [Range(0f, 1f)] public float volume = 0.5f;

    private int currentIndex = 0;
    private Coroutine typingCoroutine; // Lưu Coroutine để có thể dừng nếu cần
    private bool isTyping = false;
    private string currentFullText = "";

    void Start()
    {
        if (storySlides.Count > 0)
        {
            StartCoroutine(StartFirstSlide());
        }
    }

    IEnumerator StartFirstSlide()
    {
        // Hiển thị slide đầu tiên với hiệu ứng Fade In
        ShowSlide(0);
        yield return StartCoroutine(Fade(0, 1, 0.5f));
    }

    public void OnNextButtonClick()
    {
        // TRƯỜNG HỢP 1: Đang chạy chữ mà bấm click -> Hiện hết chữ luôn (Skip typing)
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            textMesh.text = currentFullText;
            isTyping = false;
            return;
        }

        // TRƯỜNG HỢP 2: Chữ đã chạy xong -> Qua slide tiếp theo
        currentIndex++;
        if (currentIndex < storySlides.Count)
        {
            StartCoroutine(FadeTransition(currentIndex));
        }
        else
        {
            FinishCutscene();
        }
    }

    IEnumerator FadeTransition(int index)
    {
        yield return StartCoroutine(Fade(1, 0, 0.5f));
        ShowSlide(index);
        yield return StartCoroutine(Fade(0, 1, 0.5f));
    }

    void ShowSlide(int index)
    {
        displayImage.sprite = storySlides[index].image;
        currentFullText = storySlides[index].dialogue;
        
        // Bắt đầu chạy Coroutine hiện chữ
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeText(currentFullText));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        textMesh.text = ""; 
        
        foreach (char letter in text.ToCharArray())
        {
            textMesh.text += letter;

            // --- PHẦN THÊM MỚI: PHÁT ÂM THANH ---
            // Chỉ phát âm thanh khi ký tự không phải là khoảng trắng
            if (audioSource != null && typingClip != null && !char.IsWhiteSpace(letter))
            {
                // Dùng PlayOneShot để âm thanh gõ nhanh không bị cắt ngang nhau
                audioSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(typingClip, volume);
            }
            
            yield return new WaitForSeconds(typingSpeed);
        }
        
        isTyping = false;
    }

    IEnumerator Fade(float start, float end, float duration)
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        fadeGroup.alpha = end;
    }

    public void FinishCutscene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}