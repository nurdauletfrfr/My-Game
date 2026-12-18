using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class OffRoadZone : MonoBehaviour
{
    [SerializeField] [Range(0.1f, 1f)] private float speedMultiplier = 0.5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CarController car = other.GetComponentInParent<CarController>();

        if (car != null)
        {
            car.SurfaceSpeedMultiplier = speedMultiplier;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        CarController car = other.GetComponentInParent<CarController>();

        if (car != null)
        {
            car.SurfaceSpeedMultiplier = 1f;
        }
    }
}