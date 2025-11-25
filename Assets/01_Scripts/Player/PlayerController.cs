using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    // Cấu hình Stat
    [Header("Stats")]
    public float baseMoveSpeed = 3f; // Tốc độ đi bộ cơ bản
    // [Các chỉ số khác: HP, Dame, Tốc độ, Đói sẽ nằm trong StatManager]

    // Cấu hình Input
    private Rigidbody2D rb;
    private Vector2 movementInput;
    private bool isRidingVehicle = false; // Trạng thái đang lái xe
    
    // Tham chiếu đến xe (sẽ gắn vào đối tượng xe)
    private VehicleController currentVehicle; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Lấy Input di chuyển
        movementInput.x = Input.GetAxisRaw("Horizontal"); // Trục hoành
        movementInput.y = Input.GetAxisRaw("Vertical"); // Trục tung

        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleVehicle();
        }
    }

  void FixedUpdate()
{
    // Lấy hệ số giảm tốc độ từ StatSystem (Nếu StatSystem chưa tồn tại, mặc định là 1.0f)
    float speedMultiplier = 1.0f;
    if (StatSystem.Instance != null)
    {
        speedMultiplier = StatSystem.Instance.GetCurrentSpeedMultiplier();
    }
    
    // 1. Tính toán tốc độ cơ bản
    float currentBaseSpeed = isRidingVehicle ? currentVehicle.maxSpeed : baseMoveSpeed; // Lấy tốc độ tối đa của xe
    
    // 2. Giảm tốc độ theo chỉ số từ StatSystem
    float finalSpeed = currentBaseSpeed * speedMultiplier; 

    // 3. Di chuyển bằng xe hoặc đi bộ
    if (isRidingVehicle && currentVehicle != null)
    {
        // Khi lái xe, PlayerController chỉ truyền Input
        // VehicleController sẽ tự xử lý tốc độ (tăng tốc, giảm tốc)
        currentVehicle.HandleInput(movementInput);
    }
    else
    {
        // Khi đi bộ, PlayerController tự xử lý di chuyển và áp dụng speed đã tính
        rb.MovePosition(rb.position + movementInput.normalized * finalSpeed * Time.fixedDeltaTime);
    }
}


    private void ToggleVehicle()
    {
        isRidingVehicle = !isRidingVehicle;


        if (isRidingVehicle)
        {
            // Khi lên xe: Tắt Rigidbody của người chơi và gắn vào xe
            // Logic này sẽ phức tạp hơn trong thực tế nên để làm sau

            Debug.Log("Lên xe");
        }
        else
        {
            Debug.Log("Xuống xe");
        }
    }
}