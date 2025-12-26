using UnityEngine;

public class VehicleCollisionHandler : MonoBehaviour
{
    [Header("Cấu hình")]
    public float impactThreshold = 3f; 
    public float damageMultiplier = 1.5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Kiểm tra nếu đụng vào xe lưu thông (Tag: Traffic)
        if (collision.gameObject.CompareTag("Traffic"))
        {
            float impactForce = collision.relativeVelocity.magnitude;

            if (impactForce > impactThreshold)
            {
                // 2. Chỉ gây sát thương nếu CÓ Player đang ở trên xe
                // Chúng ta check thông qua isRidingVehicle của Player
                PlayerController pc = FindFirstObjectByType<PlayerController>();
                
                if (pc != null && pc.isRidingVehicle)
                {
                    float damage = impactForce * damageMultiplier;

                    // 3. Trừ máu trực tiếp vào StatSystem
                    if (StatSystem.Instance != null)
                    {
                        StatSystem.Instance.TakeDamage(damage);
                        Debug.Log($"💥 Xe bị tông! Sát thương truyền tới Player: {damage:F1}");
                    }
                }
            }
        }
    }
}