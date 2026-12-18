using TMPro;
using UnityEngine;

public class RaceHud : MonoBehaviour
{
    private const float SpeedDisplayFactor = 12f;

    [SerializeField] private TMP_Text lapText;
    [SerializeField] private TMP_Text lapTimeText;
    [SerializeField] private TMP_Text bestTimeText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text trackNameText;
    [SerializeField] private RectTransform nitroFill;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TMP_Text finishTitleText;
    [SerializeField] private TMP_Text finishDetailsText;
    [SerializeField] private GameObject nextTrackButton;

    private CarController car;
    private LapTracker lapTracker;
    private float savedBestLap = float.MaxValue;

    public void Initialize(CarController carController, LapTracker tracker, string trackName, float savedBest)
    {
        car = carController;
        lapTracker = tracker;
        savedBestLap = savedBest;
        trackNameText.text = trackName;
        finishPanel.SetActive(false);
        countdownText.text = string.Empty;
    }

    public void ShowCountdown(string text)
    {
        countdownText.text = text;
    }

    public void HideCountdown()
    {
        countdownText.text = string.Empty;
    }

    public void ShowFinish(float raceTime, float bestLap, bool newRecord, bool canGoNext)
    {
        finishPanel.SetActive(true);
        finishTitleText.text = newRecord ? "New record!" : "Race finished";
        finishDetailsText.text = "Race time  " + TimeFormatter.Format(raceTime) +
                                 "\nBest lap  " + TimeFormatter.Format(bestLap);
        nextTrackButton.SetActive(canGoNext);
    }

    private void Update()
    {
        if (car == null || lapTracker == null)
        {
            return;
        }

        lapText.text = "Lap " + lapTracker.CurrentLap + "/" + lapTracker.TotalLaps;
        lapTimeText.text = TimeFormatter.Format(lapTracker.CurrentLapTime);
        bestTimeText.text = "Best " + FormatBest(Mathf.Min(savedBestLap, lapTracker.BestLapTime));
        speedText.text = Mathf.RoundToInt(car.CurrentSpeed * SpeedDisplayFactor) + " km/h";
        nitroFill.localScale = new Vector3(car.NitroNormalized, 1f, 1f);
    }

    private static string FormatBest(float time)
    {
        return time >= float.MaxValue ? "--:--.---" : TimeFormatter.Format(time);
    }
}