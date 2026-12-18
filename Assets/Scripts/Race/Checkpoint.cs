using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Checkpoint : MonoBehaviour
{
    private LapTracker lapTracker;
    private int index;

    public void Initialize(LapTracker tracker, int checkpointIndex)
    {
        lapTracker = tracker;
        index = checkpointIndex;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (lapTracker == null || other.GetComponentInParent<CarController>() == null)
        {
            return;
        }

        lapTracker.OnCheckpointEntered(index);
    }
}