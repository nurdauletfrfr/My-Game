using System;
using UnityEngine;

public class LapTracker : MonoBehaviour
{
    [SerializeField] private int totalLaps = 3;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private bool showDebugLabel = true;

    private Checkpoint[] checkpoints;
    private int nextCheckpointIndex;
    private int currentLap;
    private float lapTime;
    private float raceTime;
    private float bestLapTime;
    private bool isRunning;

    public event Action<int, float> LapCompleted;
    public event Action<float, float> RaceFinished;

    public int CurrentLap => currentLap;
    public int TotalLaps => totalLaps;
    public float CurrentLapTime => lapTime;
    public float RaceTime => raceTime;
    public float BestLapTime => bestLapTime;
    public bool IsRunning => isRunning;

    private void Awake()
    {
        checkpoints = GetComponentsInChildren<Checkpoint>();

        if (checkpoints.Length < 2)
        {
            Debug.LogWarning("LapTracker needs at least 2 checkpoints (index 0 is the finish line).", this);
        }

        for (int i = 0; i < checkpoints.Length; i++)
        {
            checkpoints[i].Initialize(this, i);
        }
    }

    private void Start()
    {
        if (autoStart)
        {
            StartRace();
        }
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        lapTime += Time.deltaTime;
        raceTime += Time.deltaTime;
    }

    public void StartRace()
    {
        currentLap = 1;
        nextCheckpointIndex = 1;
        lapTime = 0f;
        raceTime = 0f;
        bestLapTime = float.MaxValue;
        isRunning = true;
    }

    public void OnCheckpointEntered(int index)
    {
        if (!isRunning || index != nextCheckpointIndex)
        {
            return;
        }

        if (index == 0)
        {
            CompleteLap();
        }
        else
        {
            nextCheckpointIndex = (index + 1) % checkpoints.Length;
        }
    }

    private void CompleteLap()
    {
        bestLapTime = Mathf.Min(bestLapTime, lapTime);
        LapCompleted?.Invoke(currentLap, lapTime);
        Debug.Log("Lap " + currentLap + ": " + TimeFormatter.Format(lapTime));

        if (currentLap >= totalLaps)
        {
            isRunning = false;
            RaceFinished?.Invoke(raceTime, bestLapTime);
            return;
        }

        currentLap++;
        lapTime = 0f;
        nextCheckpointIndex = 1;
    }

    private void OnGUI()
    {
        if (!showDebugLabel)
        {
            return;
        }

        GUI.Label(new Rect(10f, 10f, 500f, 25f),
            "Lap " + currentLap + "/" + totalLaps +
            "   Lap time " + TimeFormatter.Format(lapTime) +
            "   Next checkpoint " + nextCheckpointIndex);
    }
}