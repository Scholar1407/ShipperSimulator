using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;

public class StatSystem : MonoBehaviour
{
    // Thao tác với chỉ số nên đuợc thực hiện thông qua StatSystem
    public static StatSystem Instance;

    // Chỉ số cơ bản
    public float maxHP = 100f;
    public float currentHP = 100f;
    public float currentHunger = 100f;
    public float baseAttackDamage = 5f;
    public bool isDead = false;

    // Logic giảm chỉ số
    [Header("Decay Rates (per second)")]
    [Tooltip("Tốc độ giảm đói/s. Sẽ nhân thêm nếu vận động.")]
    public float hungerDecayRate = 0.05f;
    [Tooltip("Tốc độ giảm HP/s khi đói.")]
    public float starvingDamageRate = 1f;

    //Logic Healthy
    [Header("Health Status")]
    [Range(0f, 100f)]
    public float healthinessIndex = 100f; // Chỉ số Healthy (100 là tốt)

    [Tooltip("Mức giảm chỉ số liên quan thể lực khi Healthiness thấp.")] 
    public float healthinessPenaltyMultiplier = 0.5f;
    private float _isExercisingMultiplier = 1f; // Tăng khi tập gym

    public void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    } 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) TakeDamage(999);

        // 1. Giảm chỉ số đói theo thời gian và hoạt động
        float decayRate = hungerDecayRate * _isExercisingMultiplier;
        currentHunger -= decayRate * Time.deltaTime;
    
        // 2. Nếu đói quá, giảm HP
        if (currentHunger <= 0)
        {
            currentHunger = 0;
            currentHP -= starvingDamageRate * Time.deltaTime;

            if (currentHP < 0)
            {
                // Chết hoặc nhập viện gì đó, code sau
            }
        }

        // 3. Hết máu thì chết
        if (currentHP <= 0)
        {
            currentHP = 0;
            EventManager.Instance.PlayerDeath();
        }
    }
    
    public void ConsumeFood(float hungerRestore, float healthyRestore)
    {
        currentHunger = Mathf.Min(maxHP, currentHunger + hungerRestore);
        healthinessIndex = Mathf.Clamp(healthinessIndex + healthyRestore, 0f, 100f);
    }

    public float GetCurrentSpeedMultiplier()
    {
        if (healthinessIndex < 10f) return 0.5f;
        else if (healthinessIndex < 25f) return 0.75f;
        else if (healthinessIndex < 50f) return 0.9f;
        return 1.0f;
    }
    

    public void StartExercise()
    {
        _isExercisingMultiplier = 2f; // Tăng tốc độ giảm đói khi tập gym
        // Sẽ tăng base Attack/HP/Speed sau khi tập xong
    }

    public void StopExercise()
    {
        _isExercisingMultiplier = 1f; // Quay về bình thường
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHP -= amount;
        if (currentHP <= 0)
        {
            currentHP = 0;
            isDead = true;
        
            if (EventManager.Instance != null)
            {
                Debug.Log("💀 [StatSystem] HP = 0. Đang gọi EventManager.PlayerDeath()");
                EventManager.Instance.PlayerDeath();
            }
            else
                Debug.LogError("❌ [StatSystem] EventManager.Instance bị NULL!");
            
        }
    }
}
