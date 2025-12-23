using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Stats")]
    public float maxSpeed = 10f;
    public float pushingSpeed = 2f; // Tốc độ rùa bò khi dắt bộ
    public float handling = 4f;
    public float acceleration = 8f;
    public float currentSpeed = 0f;

    // [Logic hỏng xe] thêm sau

    private Rigidbody2D rb;
    private Vector2 inputVector;
    private FuelController fuelSystem; // Tham chiếu đến bình xăng

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.freezeRotation = true;
        fuelSystem = GetComponent<FuelController>();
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
        
        // LOGIC XĂNG
        bool hasFuel = true;
        float targetMaxSpeed = maxSpeed;

        if (fuelSystem != null)
        {
            hasFuel = fuelSystem.HasFuel();
            // Nếu hết xăng, giới hạn tốc độ xuống thấp (Dắt bộ)
            if (!hasFuel)
            {
                targetMaxSpeed = pushingSpeed;
            }
        }

        // LOGIC DI CHUYỂN
        if (inputVector.magnitude > 0)
        {
            // Di chuyển tới targetMaxSpeed (tùy thuộc vào còn xăng hay không)
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetMaxSpeed, acceleration * Time.fixedDeltaTime);
            
            // Chỉ trừ xăng nếu xe đang chạy VÀ còn xăng
            if (fuelSystem != null && hasFuel)
            {
                fuelSystem.ConsumeFuel(Time.fixedDeltaTime * fuelSystem.fuelConsumptionRate);
            }
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, handling * Time.fixedDeltaTime);
        }

        Vector2 targetVelocity = inputVector.normalized * currentSpeed;
        rb.linearVelocity = targetVelocity;

        // Kéo Player theo xe
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null && pc.isRidingVehicle)
            {
                playerObj.transform.position = transform.position;
            }
        }
    }

    public bool IsOutOfFuel()
    {
        if (fuelSystem == null) return false;
        return !fuelSystem.HasFuel();
    }
}