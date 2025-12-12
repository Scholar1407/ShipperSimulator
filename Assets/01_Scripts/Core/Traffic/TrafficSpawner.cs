using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    public Transform carContainer;
    public float spawnRangeMax = 80f;
    public float spawnRangeMin = 40f;

    public GameObject[] carPrefabs; // List các loại xe (Taxi, Xe tải, Xe máy...)
    public List<Waypoint> spawnPoints; // Các điểm xuất phát (Point A, Point C...)
    
    public float minSpawnTime = 8f;
    public float maxSpawnTime = 20f;
    public int maxCars = 10;

    
    private Transform playerTransform;

    void Start()
    {   
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("⚠️ Không tìm thấy Player! Hệ thống Traffic sẽ không check khoảng cách.");
        }
        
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
            int currentCarCount = 0;
            if (carContainer != null)
            {
                currentCarCount = carContainer.childCount;
            }
            else
            {
                currentCarCount = GameObject.FindGameObjectsWithTag("Traffic").Length;
            }
            
            if (currentCarCount < maxCars) SpawnCar();
        }
    }

    void SpawnCar()
    {
        if (spawnPoints.Count == 0 || carPrefabs.Length == 0) return;

        // Chọn ngẫu nhiên 1 điểm
        Waypoint startPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

        if (playerTransform != null)
        {
            float distToPlayer = Vector2.Distance(playerTransform.position, startPoint.transform.position);
            if (distToPlayer < spawnRangeMin || distToPlayer > spawnRangeMax)
                return; // Quá gần hoặc quá xa, ko spawn
        }
        

        // KIỂM TRA QUAN TRỌNG: Điểm xuất phát phải có đường đi tiếp
        if (startPoint.nextWaypoint == null)
        {
            Debug.LogError($"Lỗi: Điểm spawn {startPoint.name} chưa nối dây (Next Waypoint bị Null)!");
            return;
        }
        
        // Kiểm tra xem điểm xuất phát có đang bị kẹt xe không?
        // Bắn 1 vòng tròn nhỏ, nếu đụng xe khác thì thôi không đẻ nữa
        Collider2D hit = Physics2D.OverlapCircle(startPoint.transform.position, 1f);
        if (hit != null && hit.CompareTag("Traffic")) return; // Đang kẹt xe

        // Chọn ngẫu nhiên 1 loại xe
        GameObject selectedCar = carPrefabs[Random.Range(0, carPrefabs.Length)];
        GameObject newCar = Instantiate(selectedCar, startPoint.transform.position, Quaternion.identity, carContainer);
        
        // Cài đặt Waypoint cho xe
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