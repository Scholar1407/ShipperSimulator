using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Playlist Nhạc Nền")]
    [Tooltip("Kéo thả các file nhạc vào đây")]
    public List<AudioClip> backgroundMusicList;

    [Header("Cấu hình")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    public bool shuffle = true; // Chế độ phát ngẫu nhiên

    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton: Chỉ giữ lại 1 DJ duy nhất
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Giữ nhạc không bị ngắt khi chuyển scene
            
            // Tự tạo AudioSource nếu chưa có
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSource.loop = false; // Tắt loop bài lẻ để còn chuyển bài
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayNextTrack();
    }

    private void Update()
    {
        // Kiểm tra nếu nhạc tắt (hết bài) thì chuyển bài mới
        if (!audioSource.isPlaying)
        {
            PlayNextTrack();
        }
        
        // Cập nhật volume realtime (để bạn chỉnh trong Inspector nghe thử cho dễ)
        audioSource.volume = musicVolume;
    }

    public void PlayNextTrack()
    {
        if (backgroundMusicList.Count == 0) return;

        AudioClip nextClip;

        if (shuffle)
        {
            int randomIndex = Random.Range(0, backgroundMusicList.Count);
            nextClip = backgroundMusicList[randomIndex];
        }
        else
        {
            // Logic phát tuần tự (nếu cần thì mở rộng sau)
            nextClip = backgroundMusicList[0]; 
        }

        audioSource.clip = nextClip;
        audioSource.Play();
    }
}