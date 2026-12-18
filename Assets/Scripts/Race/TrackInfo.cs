using UnityEngine;

public class TrackInfo : MonoBehaviour
{
    [SerializeField] private Transform startPoint;

    public Transform StartPoint => startPoint;
}