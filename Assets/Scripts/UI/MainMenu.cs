using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject selectPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TMP_Text trackNameText;
    [SerializeField] private TMP_Text trackInfoText;
    [SerializeField] private TMP_Text carNameText;
    [SerializeField] private TMP_Text carStatsText;
    [SerializeField] private Image carPreview;
    [SerializeField] private Button startButton;

    private int trackIndex;
    private int carIndex;

    private void Start()
    {
        trackIndex = GameManager.Instance.SelectedTrackIndex;
        carIndex = GameManager.Instance.SelectedCarIndex;
        ShowMain();
    }

    public void ShowMain()
    {
        SetPanels(true, false, false);
    }

    public void ShowSelect()
    {
        SetPanels(false, true, false);
        RefreshSelection();
    }

    public void ShowSettings()
    {
        SetPanels(false, false, true);
    }

    public void NextTrack()
    {
        trackIndex = Wrap(trackIndex + 1, GameManager.Instance.Tracks.Length);
        RefreshSelection();
    }

    public void PreviousTrack()
    {
        trackIndex = Wrap(trackIndex - 1, GameManager.Instance.Tracks.Length);
        RefreshSelection();
    }

    public void NextCar()
    {
        carIndex = Wrap(carIndex + 1, GameManager.Instance.Cars.Length);
        RefreshSelection();
    }

    public void PreviousCar()
    {
        carIndex = Wrap(carIndex - 1, GameManager.Instance.Cars.Length);
        RefreshSelection();
    }

    public void StartRace()
    {
        GameManager manager = GameManager.Instance;
        manager.SelectTrack(trackIndex);
        manager.SelectCar(carIndex);
        manager.LoadRace();
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void SetPanels(bool main, bool select, bool settings)
    {
        mainPanel.SetActive(main);
        selectPanel.SetActive(select);
        settingsPanel.SetActive(settings);
    }

    private void RefreshSelection()
    {
        GameManager manager = GameManager.Instance;

        TrackData track = manager.Tracks[trackIndex];
        bool unlocked = manager.IsTrackUnlocked(trackIndex);
        float best = SaveSystem.GetBestLap(track.saveKey);
        string bestText = best >= float.MaxValue ? "--:--.---" : TimeFormatter.Format(best);

        trackNameText.text = track.displayName;
        trackInfoText.text = unlocked
            ? "Best lap  " + bestText + "   |   " + track.totalLaps + " laps"
            : "Locked: finish the previous track";
        startButton.interactable = unlocked;

        CarData car = manager.Cars[carIndex];
        carNameText.text = car.displayName;
        carStatsText.text = "Top speed " + Mathf.RoundToInt(car.maxSpeed * RaceHud.SpeedDisplayFactor) + " km/h" +
                            "\nGrip " + car.grip;
        carPreview.color = car.bodyColor;
    }

    private static int Wrap(int value, int length)
    {
        return (value % length + length) % length;
    }
}