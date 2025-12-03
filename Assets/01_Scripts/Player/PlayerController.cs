using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    // Cấu hình Stat
    [Header("Stats")]
    public float baseMoveSpeed = 3f;

    // Cấu hình Input
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movementInput;
    public bool isRidingVehicle = false;

    // Tham chiếu đến xe (sẽ gắn vào đối tượng xe)
    private VehicleController currentVehicle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        // Lấy component Animator
        animator = GetComponent<Animator>();

        // Kiểm tra an toàn: Đảm bảo Animator và Rigidbody tồn tại
        if (animator == null) Debug.LogError("Animator component missing on Player.");
        if (rb == null) Debug.LogError("Rigidbody2D component missing on Player.");
    }

    void Update()
    {
        // 1. Lấy Input
        HandleInput();

        // 2. Gửi input cho Animator
        HandleAnimations();

        // 3. Bấm E để lên/xuống xe
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleVehicle();
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleFlipping();
    }

    private void HandleInput()
    {
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
    }

    private void HandleAnimations()
    {
        if (animator == null) return;

        bool isMoving = movementInput.sqrMagnitude > 0.01f;
        animator.SetBool("isMoving", isMoving);

        if (isMoving)
        {
            animator.SetFloat("moveX", movementInput.x);
            animator.SetFloat("moveY", movementInput.y);
        }
    }

    private void HandleMovement()
    {
        if (isRidingVehicle && currentVehicle != null)
        {
            currentVehicle.HandleInput(movementInput);
            return; 
        }

        // 1. Tính toán hệ số giảm hiệu suất tốc độ
        float speedMultiplier = 1.0f;
        if (StatSystem.Instance != null)
        {
            speedMultiplier = StatSystem.Instance.GetCurrentSpeedMultiplier();
        }
        float finalSpeed = baseMoveSpeed * speedMultiplier;

        // 2. Thực hiện di chuyển
        if (rb != null)
        {
          rb.MovePosition(rb.position + movementInput.normalized * finalSpeed * Time.fixedDeltaTime);
        }
    }

    private void HandleFlipping()
    {
        Vector3 currentScale = transform.localScale;
        if (movementInput.x > 0) currentScale.x = Mathf.Abs(currentScale.x);
        else if (movementInput.x < 0) currentScale.x = -Mathf.Abs(currentScale.x);
        transform.localScale = currentScale;
    }

    public void AttemptToggleVehicle(VehicleController vehicle)
    {
        if (!isRidingVehicle)
        {
            currentVehicle = vehicle;
        }

        ToggleVehicle();
    }
    
    private void ToggleVehicle()
    {
        if (!isRidingVehicle && currentVehicle == null)
        {
            Debug.LogWarning("Lỗi logic: ToggleVehicle được gọi mà không có xe.");
            return;
        }

        isRidingVehicle = !isRidingVehicle;
        SpriteRenderer playerSprite = GetComponent<SpriteRenderer>();

        if (isRidingVehicle)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;  // Player: Kinematic (Tắt vật lý, di chuyển theo xe)
            playerSprite.enabled = false;             // Player: Ẩn Sprite
            
            // Xe: Dynamic (Bật vật lý và điều khiển)
            currentVehicle.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

            // Đặt Player vào vị trí Xe
            transform.position = currentVehicle.transform.position;
            Debug.Log("Lên xe");
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Dynamic;     // Player: Dynamic (Bật lại vật lý)
            playerSprite.enabled = true;               // Player: Hiện Sprite
            
            // Xe: Kinematic (Tắt vật lý, dừng lại)
            currentVehicle.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

            // Đặt Player xuống bên cạnh xe (tránh bị kẹt)
            transform.position = currentVehicle.transform.position + new Vector3(1, 0, 0);
            Debug.Log("Xuống xe");
        }
    }
}