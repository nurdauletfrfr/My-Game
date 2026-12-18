using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class CarController : MonoBehaviour
{
    private const float ReverseSpeedFactor = 0.4f;
    private const float BrakeMultiplier = 1.5f;
    private const float OverspeedDrag = 4f;
    private const float MinSpeedToSteer = 2f;

    [SerializeField] private CarData carData;

    private Rigidbody2D rb;
    private SpriteRenderer bodyRenderer;
    private float throttleInput;
    private float steerInput;
    private bool nitroHeld;
    private float nitroAmount;
    private bool inputEnabled = true;

    public CarData Data => carData;
    public float CurrentSpeed => rb.linearVelocity.magnitude;
    public float NitroNormalized => carData.nitroCapacity > 0f ? nitroAmount / carData.nitroCapacity : 0f;
    public float SurfaceSpeedMultiplier { get; set; } = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyRenderer = GetComponentInChildren<SpriteRenderer>();

        if (carData == null)
        {
            Debug.LogError("CarController has no CarData assigned.", this);
            return;
        }

        ApplyCarData();
    }

    public void SetCarData(CarData newData)
    {
        carData = newData;
        ApplyCarData();
    }

    public void SetInputEnabled(bool isEnabled)
    {
        inputEnabled = isEnabled;

        if (!isEnabled)
        {
            throttleInput = 0f;
            steerInput = 0f;
            nitroHeld = false;
        }
    }

    private void Update()
    {
        if (carData == null || !inputEnabled)
        {
            return;
        }

        ReadInput();
    }

    private void FixedUpdate()
    {
        if (carData == null)
        {
            return;
        }

        Vector2 forward = transform.up;
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, forward);
        bool boosting = nitroHeld && throttleInput > 0f && nitroAmount > 0f;

        UpdateNitro(boosting);
        ApplyEngineForce(forward, forwardSpeed, boosting);
        ApplyGrip();
        ApplySteering(forwardSpeed);
    }

    private void ApplyCarData()
    {
        rb.linearDamping = carData.drag;
        rb.angularDamping = 10f;
        nitroAmount = carData.nitroCapacity;

        if (bodyRenderer != null)
        {
            bodyRenderer.color = carData.bodyColor;
        }
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        throttleInput = GetAxis(
            keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed,
            keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);

        steerInput = GetAxis(
            keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed,
            keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);

        nitroHeld = keyboard.spaceKey.isPressed;
    }

    private static float GetAxis(bool positive, bool negative)
    {
        return (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }

    private void UpdateNitro(bool boosting)
    {
        if (boosting)
        {
            nitroAmount -= carData.nitroDrainRate * Time.fixedDeltaTime;
        }
        else if (!nitroHeld)
        {
            nitroAmount += carData.nitroRefillRate * Time.fixedDeltaTime;
        }

        nitroAmount = Mathf.Clamp(nitroAmount, 0f, carData.nitroCapacity);
    }

    private void ApplyEngineForce(Vector2 forward, float forwardSpeed, bool boosting)
    {
        float maxSpeed = carData.maxSpeed * SurfaceSpeedMultiplier;
        float force = carData.acceleration;

        if (boosting)
        {
            maxSpeed *= carData.nitroSpeedMultiplier;
            force *= carData.nitroForceMultiplier;
        }

        if (forwardSpeed > maxSpeed)
        {
            rb.AddForce(-forward * ((forwardSpeed - maxSpeed) * OverspeedDrag));
        }

        if (throttleInput > 0f && forwardSpeed < maxSpeed)
        {
            rb.AddForce(forward * (force * throttleInput));
        }
        else if (throttleInput < 0f && forwardSpeed > -maxSpeed * ReverseSpeedFactor)
        {
            float brake = forwardSpeed > 0f ? BrakeMultiplier : 1f;
            rb.AddForce(forward * (carData.acceleration * brake * throttleInput));
        }
    }

    private void ApplyGrip()
    {
        Vector2 forward = transform.up;
        Vector2 right = transform.right;
        Vector2 velocity = rb.linearVelocity;

        float forwardSpeed = Vector2.Dot(velocity, forward);
        float lateralSpeed = Vector2.Dot(velocity, right);
        float keptLateralSpeed = lateralSpeed * Mathf.Exp(-carData.grip * Time.fixedDeltaTime);

        rb.linearVelocity = forward * forwardSpeed + right * keptLateralSpeed;
    }

    private void ApplySteering(float forwardSpeed)
    {
        float steerStrength = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / MinSpeedToSteer);
        float direction = forwardSpeed >= 0f ? 1f : -1f;
        float rotationChange = steerInput * carData.turnSpeed * steerStrength * direction * Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation - rotationChange);
    }
}