using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    // Cấu hình Stat
    [Header("Stats")]
    public float baseMoveSpeed = 3f;
    public bool isRidingVehicle = false;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movementInput;

    // Tham chiếu đến xe (sẽ gắn vào đối tượng xe)
    private VehicleController currentVehicle;
    private VehicleController nearbyVehicle;
    private float lastFacingDirection = 1f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        animator = GetComponent<Animator>();
    }

    void Update()
    {   
        if (checkInputLock()) return;

        // 1. Lấy Input Di chuyển
        HandleInput();
        
        // 2. Lấy Input Tương tác (Bấm E) - THÊM MỚI VÀO ĐÂY
        HandleInteraction();

        // 3. Gửi input cho Animator
        HandleAnimations();
    }

    void LateUpdate()
    {
        HandleFlipping();
    }
    void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleInput()
    {
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
    }

    private void HandleAnimations()
    {
        if (animator == null) return;

        // Cập nhật trạng thái lái xe cho Animator
        animator.SetBool("isRiding", isRidingVehicle);

        bool isPushing = false;
        if (isRidingVehicle && currentVehicle != null) // Chỉ kiểm tra dắt bộ khi đang trên xe
            if (currentVehicle.IsOutOfFuel()) // Nếu xe báo hết xăng -> Bật mode dắt bộ
                isPushing = true;

        animator.SetBool("isPushing", isPushing);

        // Logic Animation khi đi bộ
        // if (!isRidingVehicle)
        // {
            bool isMoving = movementInput.sqrMagnitude > 0.01f;
            animator.SetBool("isMoving", isMoving);

            if (isMoving)
            {
                animator.SetFloat("moveX", movementInput.x);
                animator.SetFloat("moveY", movementInput.y);
            }
        // }
        // else if (isRidingVehicle)
        // {
        //     bool isMoving = movementInput.sqrMagnitude > 0.01f;
        //     animator.SetBool("isMoving", isMoving);

        //     if (isMoving)
        //     {
        //         animator.SetFloat("moveX", movementInput.x);
        //         animator.SetFloat("moveY", movementInput.y);
        //     }
        // }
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
        if (StatSystem.Instance != null) speedMultiplier = StatSystem.Instance.GetCurrentSpeedMultiplier();
        float finalSpeed = baseMoveSpeed * speedMultiplier;

        // 2. Thực hiện di chuyển
        if (rb != null)
        {
          rb.MovePosition(rb.position + movementInput.normalized * finalSpeed * Time.fixedDeltaTime);
        }
    }

    private void HandleFlipping()
    {
        if (movementInput.x > 0) lastFacingDirection = 1f;
        else if (movementInput.x < 0) lastFacingDirection = -1f;

        float animatedScaleX = Mathf.Abs(transform.localScale.x);
        float animatedScaleY = transform.localScale.y;
        float finalDirection = lastFacingDirection;

        if (isRidingVehicle) finalDirection *= -1; // Này là do animation bị ngược nên sài trick lỏ 

        transform.localScale = new Vector3(animatedScaleX * finalDirection, animatedScaleY, transform.localScale.z);

        if (isRidingVehicle && currentVehicle != null)
        {
            Vector3 vehicleScale = currentVehicle.transform.localScale;
            vehicleScale.x = Mathf.Abs(vehicleScale.x) * finalDirection;
            currentVehicle.transform.localScale = vehicleScale;
        }
    }
    
    private void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // TRƯỜNG HỢP 1: Đang lái xe -> Thì xuống xe
            if (isRidingVehicle)
            {
                ToggleVehicle();
            }
            // TRƯỜNG HỢP 2: Chưa lái xe NHƯNG có xe bên cạnh -> Thì lên xe
            else if (nearbyVehicle != null)
            {
                AttemptToggleVehicle(nearbyVehicle);
            }
        }
    }

    public void SetNearbyVehicle(VehicleController vehicle)
    {
        nearbyVehicle = vehicle;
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
        if (currentVehicle == null) return;

        isRidingVehicle = !isRidingVehicle;
        SpriteRenderer vehicleSprite = currentVehicle.GetComponent<SpriteRenderer>();
        FuelController fuelController = currentVehicle.GetComponent<FuelController>(); // Lấy FuelController
        Collider2D playerCollider = GetComponent<Collider2D>();

        if (isRidingVehicle)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;  // Player: Kinematic (Tắt vật lý, di chuyển theo xe)
            if (playerCollider != null) playerCollider.enabled = false;
            GetComponent<SpriteRenderer>().enabled = true;  
            
            // Xe: Dynamic (Bật vật lý và điều khiển)
            currentVehicle.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            if (vehicleSprite != null) vehicleSprite.enabled = false;

            // Đặt Player vào vị trí Xe
            transform.position = currentVehicle.transform.position;

            // BẬT UI XĂNG
            if (fuelController != null) fuelController.ToggleFuelUI(true);

            nearbyVehicle = null;
            Debug.Log("Bấm E để xuống xe");
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Dynamic;     // Player: Dynamic (Bật lại vật lý)
            if (playerCollider != null) playerCollider.enabled = true;
            
            // Xe: Kinematic (Tắt vật lý, dừng lại, và HIỆN lại Sprite xe)
            currentVehicle.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            currentVehicle.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            if (vehicleSprite != null) vehicleSprite.enabled = true;
            
            // Đặt Player xuống bên cạnh xe (tránh bị kẹt)
            transform.position = currentVehicle.transform.position + new Vector3(0, -1/2, 0);

            // Logic flip
            Vector3 vehicleScale = currentVehicle.transform.localScale;
            vehicleScale.x = Mathf.Abs(vehicleScale.x) * lastFacingDirection;
            currentVehicle.transform.localScale = vehicleScale;
            
            Vector3 playerScale = transform.localScale;
            playerScale.x = Mathf.Abs(playerScale.x) * lastFacingDirection;
            transform.localScale = playerScale;

            // TẮT UI XĂNG
            if (fuelController != null) fuelController.ToggleFuelUI(false);

            nearbyVehicle = currentVehicle;
            Debug.Log("Bấm E để lên xe");
        }
    }

    private bool checkInputLock()
    {
        if (DeliveryUIManager.Instance != null && DeliveryUIManager.Instance.isUIOpen)
        {
            movementInput = Vector2.zero;
            return true;
        }

        return false;
    }
}
