using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    public GameObject[] carPrefabs; // List các loại xe (Taxi, Xe tải, Xe máy...)
    public List<Waypoint> spawnPoints; // Các điểm xuất phát (Point A, Point C...)
    
    public float minSpawnTime = 8f;
    public float maxSpawnTime = 20f;
    public int maxCars = 10;

    private int currentCarCount = 0;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // 1. Chờ random thời gian
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            // 2. Kiểm tra giới hạn số lượng
            currentCarCount = GameObject.FindGameObjectsWithTag("Traffic").Length;
            
            if (currentCarCount < maxCars)
            {
                SpawnCar();
            }
        }
    }

    void SpawnCar()
    {
        if (spawnPoints.Count == 0 || carPrefabs.Length == 0) return;

        // A. Chọn ngẫu nhiên 1 điểm xuất phát
        Waypoint startPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

        // KIỂM TRA QUAN TRỌNG: Điểm xuất phát phải có đường đi tiếp
        if (startPoint.nextWaypoint == null)
        {
            Debug.LogError($"Lỗi: Điểm spawn {startPoint.name} chưa nối dây (Next Waypoint bị Null)!");
            return;
        }
        
        // B. Kiểm tra xem điểm xuất phát có đang bị kẹt xe không?
        // Bắn 1 vòng tròn nhỏ, nếu đụng xe khác thì thôi không đẻ nữa
        Collider2D hit = Physics2D.OverlapCircle(startPoint.transform.position, 1f);
        if (hit != null && hit.CompareTag("Traffic")) 
        {
            return; // Đang kẹt xe, hủy lượt này
        }

        // C. Chọn ngẫu nhiên 1 loại xe
        GameObject selectedCar = carPrefabs[Random.Range(0, carPrefabs.Length)];

        // D. Sinh ra xe
        GameObject newCar = Instantiate(selectedCar, startPoint.transform.position, Quaternion.identity);
        
        // E. Cài đặt Waypoint cho xe
        TrafficCar carScript = newCar.GetComponent<TrafficCar>();
        if (carScript != null)
        {
            // THAY ĐỔI: Gán mục tiêu là ĐIỂM TIẾP THEO luôn
            carScript.currentTarget = startPoint.nextWaypoint; 
            
            // Xoay đầu xe ngay lập tức về hướng đi cho đỡ bị "giật"
            Vector3 dir = startPoint.nextWaypoint.transform.position - startPoint.transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            newCar.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }
}