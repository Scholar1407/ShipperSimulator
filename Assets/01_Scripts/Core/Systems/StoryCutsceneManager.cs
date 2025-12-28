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
    public CanvasGroup fadeGroup; // Dùng để làm hiệu ứng Fade

    private int currentIndex = 0;

    void Start()
    {
        if (storySlides.Count > 0)
        {
            ShowSlide(0);
        }
    }

    public void OnNextButtonClick()
    {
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
        // Fade Out (Mờ dần)
        yield return StartCoroutine(Fade(1, 0, 0f));
        
        ShowSlide(index);
        
        // Fade In (Hiện dần)
        yield return StartCoroutine(Fade(0, 1, 0f));
    }

    void ShowSlide(int index)
    {
        displayImage.sprite = storySlides[index].image;
        textMesh.text = storySlides[index].dialogue;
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