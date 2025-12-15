using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PedestrianSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    public Transform npcContainer;
    public float spawnRangeMax = 60f;
    public float spawnRangeMin = 30f;

    public GameObject[] npcPrefabs; 
    public List<Waypoint> spawnPoints; 
    
    public float minSpawnTime = 20f;
    public float maxSpawnTime = 100f;
    public int maxNPC = 10;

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
            int currentNPCCount = 0;
            if (npcContainer != null)
            {
                currentNPCCount = npcContainer.childCount;
            }
            else
            {
                currentNPCCount = GameObject.FindGameObjectsWithTag("Traffic").Length;
            }
            
            if (currentNPCCount < maxNPC) SpawnNPC();
        }
    }

    void SpawnNPC()
    {
        if (spawnPoints.Count == 0 || npcPrefabs.Length == 0) return;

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
        
        // Kiểm tra xem điểm xuất phát có đang bị kẹt không?
        // Bắn 1 vòng tròn nhỏ, nếu đụng NPC khác thì thôi không đẻ nữa
        Collider2D hit = Physics2D.OverlapCircle(startPoint.transform.position, 1f);
        if (hit != null && hit.CompareTag("Traffic")) return; // Đang kẹt

        // Chọn ngẫu nhiên 1 NPC
        GameObject selectedNPC = npcPrefabs[Random.Range(0, npcPrefabs.Length)];
        GameObject newNPC = Instantiate(selectedNPC, startPoint.transform.position, Quaternion.identity, npcContainer);
        
        // Cài đặt Waypoint cho NPC
        Pedestrian NPCScript = newNPC.GetComponent<Pedestrian>();
        if (NPCScript != null)
        {
            // THAY ĐỔI: Gán mục tiêu là ĐIỂM TIẾP THEO luôn
            NPCScript.currentTarget = startPoint.nextWaypoint; 
            
            // Xoay đầu xe ngay lập tức về hướng đi cho đỡ bị "giật"
            Vector3 dir = startPoint.nextWaypoint.transform.position - startPoint.transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            newNPC.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }
}