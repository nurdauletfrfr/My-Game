using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float turnSpeed = 150f;

    private Rigidbody2D rb;
    private float throttleInput;
    private float steerInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        throttleInput = Input.GetAxisRaw("Vertical");
        steerInput = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        rb.AddForce(transform.up * throttleInput * acceleration);

        float speed = rb.GetPointVelocity(rb.position).magnitude;
        float turnFactor = Mathf.Clamp01(speed / 2f);
        rb.MoveRotation(rb.rotation - steerInput * turnSpeed * turnFactor * Time.fixedDeltaTime);
    }
}