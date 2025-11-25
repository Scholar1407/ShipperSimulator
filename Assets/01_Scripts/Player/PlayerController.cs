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
        float speed = isRidingVehicle ? currentVehicle.currentSpeed : baseMoveSpeed;

        // Di chuyển bằng xe hoặc đi bộ
        if (isRidingVehicle && currentVehicle != null)
        {
            // Nếu đang lái xe, input sẽ chuyển cho VeichicleController
            currentVehicle.HandleInput(movementInput);
        }
        else
        {
            // Di chuyển đi bộ
            rb.MovePosition(rb.position + movementInput.normalized * speed * Time.fixedDeltaTime);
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