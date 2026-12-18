using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float followSharpness = 8f;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target != null)
        {
            transform.position = GetDesiredPosition();
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, GetDesiredPosition(), blend);
    }

    private Vector3 GetDesiredPosition()
    {
        return new Vector3(target.position.x, target.position.y, transform.position.z);
    }
}