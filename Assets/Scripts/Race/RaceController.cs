using System.Collections;
using UnityEngine;

public class RaceController : MonoBehaviour
{
    [SerializeField] private GameObject carPrefab;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private RaceHud hud;
    [SerializeField] private int countdownSeconds = 3;

    private TrackData trackData;
    private LapTracker lapTracker;
    private CarController car;

    public bool IsFinished { get; private set; }

    private void Start()
    {
        GameManager manager = GameManager.Instance;
        trackData = manager.SelectedTrack;

        GameObject trackObject = Instantiate(trackData.trackPrefab, Vector3.zero, Quaternion.identity);
        lapTracker = trackObject.GetComponent<LapTracker>();
        lapTracker.Configure(trackData.totalLaps);
        lapTracker.RaceFinished += OnRaceFinished;

        Transform startPoint = trackObject.GetComponent<TrackInfo>().StartPoint;
        GameObject carObject = Instantiate(carPrefab, startPoint.position, startPoint.rotation);
        car = carObject.GetComponent<CarController>();
        car.SetCarData(manager.SelectedCar);
        car.SetInputEnabled(false);
        cameraFollow.SetTarget(carObject.transform);

        hud.Initialize(car, lapTracker, trackData.displayName, SaveSystem.GetBestLap(trackData.saveKey));
        StartCoroutine(CountdownRoutine());
    }

    private void OnDestroy()
    {
        if (lapTracker != null)
        {
            lapTracker.RaceFinished -= OnRaceFinished;
        }
    }

    public void Retry()
    {
        GameManager.Instance.LoadRace();
    }

    public void NextTrack()
    {
        GameManager manager = GameManager.Instance;
        manager.SelectTrack(manager.SelectedTrackIndex + 1);
        manager.LoadRace();
    }

    public void BackToMenu()
    {
        GameManager.Instance.LoadMenu();
    }

    private IEnumerator CountdownRoutine()
    {
        for (int i = countdownSeconds; i > 0; i--)
        {
            hud.ShowCountdown(i.ToString());
            yield return new WaitForSeconds(1f);
        }

        hud.ShowCountdown("GO!");
        car.SetInputEnabled(true);
        lapTracker.StartRace();

        yield return new WaitForSeconds(0.7f);
        hud.HideCountdown();
    }

    private void OnRaceFinished(float raceTime, float bestLap)
    {   IsFinished = true;
        car.SetInputEnabled(false);

        GameManager manager = GameManager.Instance;
        bool newRecord = SaveSystem.TrySaveBestLap(trackData.saveKey, bestLap);
        manager.CompleteTrack(manager.SelectedTrackIndex);

        hud.ShowFinish(raceTime, bestLap, newRecord, manager.CanSelectNextTrack);
    }
}