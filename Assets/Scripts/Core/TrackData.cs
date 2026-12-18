using UnityEngine;

[CreateAssetMenu(fileName = "TrackData", menuName = "Rush Hour/Track Data")]
public class TrackData : ScriptableObject
{
    public string displayName = "Track";
    public string saveKey = "track_01";
    public GameObject trackPrefab;
    public int totalLaps = 3;
}