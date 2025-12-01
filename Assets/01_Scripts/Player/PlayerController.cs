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
        private bool isRidingVehicle = false;
        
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
            // Kiểm tra Player có đang điều khiển xe không
            if (isRidingVehicle && currentVehicle != null)
            {
                currentVehicle.HandleInput(movementInput);
                return; // Thoát nếu đang lái xe
            }
            // --- Logic Đi bộ ---
            
            // 1. Tính toán hệ số giảm hiệu suất tốc độ
            float speedMultiplier = 1.0f;
            if (StatSystem.Instance != null)
            {
                speedMultiplier = StatSystem.Instance.GetCurrentSpeedMultiplier();
            }
            float finalSpeed = baseMoveSpeed * speedMultiplier; 

            // 2. Thực hiện di chuyển
            rb.MovePosition(rb.position + movementInput.normalized * finalSpeed * Time.fixedDeltaTime);    
        }

        private void HandleFlipping()
        {
            Vector3 currentScale = transform.localScale;
            if (movementInput.x > 0) currentScale.x = Mathf.Abs(currentScale.x);
            else if (movementInput.x < 0) currentScale.x = -Mathf.Abs(currentScale.x); 
            transform.localScale = currentScale;
        }

        private void ToggleVehicle()
        {   
            if (!isRidingVehicle && currentVehicle == null)
            {
                Debug.LogWarning("Không thể lên xe: Chưa có đối tượng xe được tham chiếu.");
                return; 
            }
            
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