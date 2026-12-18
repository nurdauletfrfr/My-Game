using UnityEngine;

[CreateAssetMenu(fileName = "CarData", menuName = "Rush Hour/Car Data")]
public class CarData : ScriptableObject
{
    [Header("Info")]
    public string displayName = "Car";
    public Color bodyColor = Color.red;

    [Header("Driving")]
    public float maxSpeed = 10f;
    public float acceleration = 16f;
    public float turnSpeed = 160f;
    public float grip = 8f;
    public float drag = 1f;

    [Header("Nitro")]
    public float nitroCapacity = 3f;
    public float nitroDrainRate = 1f;
    public float nitroRefillRate = 0.5f;
    public float nitroSpeedMultiplier = 1.4f;
    public float nitroForceMultiplier = 1.6f;
}