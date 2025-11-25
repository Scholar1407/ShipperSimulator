using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Stats")]
    public float maxSpeed = 10f;
    public float handling = 4f;
    public float acceleration = 8f;
    public float currentSpeed = 0f;

    // Logic hỏng xe sẽ được thêm sau ở đây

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
        // Logic tăng giảm tốc độ dựa trên input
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
    }

    // Logic va chạm: OnCollisionEnter2D sẽ được thêm sau ở đây
}
