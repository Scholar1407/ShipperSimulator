using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Stats")]
    public float maxSpeed = 10f;
    public float handling = 4f;
    public float acceleration = 8f;
    public float currentSpeed = 0f;

    // [Logic hỏng xe] thêm sau

    private Rigidbody2D rb;
    private Vector2 inputVector; // Nhận từ PlayerController

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.freezeRotation = true;

    }

    // Input nhận từ PlayerController
    public void HandleInput(Vector2 input)
    {
        inputVector = input;
    }

    public void FixedUpdate()
    {
        // Chỉ xử lý logic lái xe khi nó là Dynamic (đang được lái)
        if (rb.bodyType != RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = Vector2.zero;
            currentSpeed = 0f;
            return;
        }

        // [Logic tăng giảm tốc độ dựa trên input]
        if (inputVector.magnitude > 0)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.fixedDeltaTime); // Tăng tốc
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, handling * Time.fixedDeltaTime); // Giảm tốc
        }

        // Di chuyển xe dựa trên input và tốc độ hiện tại
        rb.MovePosition(rb.position + inputVector.normalized * currentSpeed * Time.fixedDeltaTime);
        Vector2 targetVelocity = inputVector.normalized * currentSpeed;
        rb.linearVelocity = targetVelocity;

        // --- Kéo Player theo xe (Logic bổ sung) ---
        // Tìm Player (cách tìm này không hiệu quả, nhưng tạm thời dùng để test)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            
            // Nếu Player đang lái xe (là Kinematic), kéo nó theo
            if (pc != null && pc.isRidingVehicle)
            {
                playerObj.transform.position = transform.position;
            }
        }
        
    }

    // [Logic va chạm: OnCollisionEnter2D] thêm sau
}