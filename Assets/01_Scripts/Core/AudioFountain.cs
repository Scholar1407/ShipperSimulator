using UnityEngine;
using System.Collections;

public class AudioFountain : MonoBehaviour
{
    private AudioSource audioSource;
    public float fadeSpeed = 1f; // Tốc độ chuyển âm lượng
    private float targetVolume = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 0f; // Bắt đầu bằng im lặng
    }

    void Update()
    {
        // Xử lý tăng/giảm âm lượng mượt mà
        if (Mathf.Abs(audioSource.volume - targetVolume) > 0.01f)
        {
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, targetVolume, fadeSpeed * Time.deltaTime);
        }

        // Tối ưu: Nếu volume = 0 thì Pause luôn cho nhẹ máy
        if (audioSource.volume <= 0.01f && audioSource.isPlaying && targetVolume == 0f)
        {
            audioSource.Pause();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!audioSource.isPlaying) audioSource.Play();
            targetVolume = 0.2f; // Vặn to lên mức tối đa (100%)
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            targetVolume = 0f; // Vặn nhỏ về 0
        }
    }
}