using UnityEngine;

public class VehicleControl : MonoBehaviour
{
    [Header("Vehicle Stats")]
    public float maxSpeed = 10f;
    public float handling = 4f;
    public float acceleration = 8f;
    public float currentSpeed = 0f;

    private Rigidbody2D rb;
    private Vector2 inputVector;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.freezeRotation = true;
    }

    public void HandleInput(Vector2 input)
    {
        inputVector = input;
    }

    public void FixedUpdate()
    {
        if (rb.bodyType != RigidbodyType2D.Dynamic)
        {
            // Unity 6 dùng linearVelocity, Unity cũ dùng velocity
            // Nếu bạn dùng bản cũ thì sửa thành rb.velocity = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            currentSpeed = 0f;
            return;
        }

        if (inputVector.magnitude > 0.1f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, handling * Time.fixedDeltaTime);
        }

        Vector2 targetVelocity = inputVector.normalized * currentSpeed;
        rb.linearVelocity = targetVelocity;

        // SỬA: Đã XÓA đoạn tìm Player và kéo Player. 
        // Việc Player đi theo xe là trách nhiệm của PlayerControl.cs, không phải của xe.
    }
}