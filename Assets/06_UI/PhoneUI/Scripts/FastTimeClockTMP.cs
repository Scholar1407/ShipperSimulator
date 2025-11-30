using UnityEngine;
using TMPro;

public class FastTimeClockTMP : MonoBehaviour
{
    public TextMeshProUGUI clockText;

    // 20 phút thực = 1200 giây để hoàn thành 24 giờ
    public float realTimePerDay = 1200f;

    private float currentClockTime = 0f; // Bắt đầu từ 00:00
    private float secondsPerGameHour;

    void Start()
    {
        // 1 giờ trong game tốn bao nhiêu giây thực
        secondsPerGameHour = realTimePerDay / 24f;
    }

    void Update()
    {
        // Tăng thời gian dựa trên thời gian thực
        currentClockTime += Time.deltaTime * (3600f / secondsPerGameHour);

        // Reset về 01:00 khi vượt quá 24h
        if (currentClockTime >= 86400f)
        {
            currentClockTime = 3600f;
        }

        // Tách giờ và phút
        int hours = Mathf.FloorToInt(currentClockTime / 3600f);
        int minutes = Mathf.FloorToInt((currentClockTime % 3600f) / 60f);

        // In dạng 24h
        clockText.text = $"{hours:00}:{minutes:00}";
    }
}
