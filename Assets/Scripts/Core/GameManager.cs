using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public const string MenuSceneName = "MainMenu";
    public const string RaceSceneName = "Race";

    [SerializeField] private TrackData[] tracks;
    [SerializeField] private CarData[] cars;

    private int selectedTrackIndex;
    private int selectedCarIndex;

    public static GameManager Instance { get; private set; }

    public TrackData[] Tracks => tracks;
    public CarData[] Cars => cars;
    public int SelectedTrackIndex => selectedTrackIndex;
    public int SelectedCarIndex => selectedCarIndex;
    public TrackData SelectedTrack => tracks[selectedTrackIndex];
    public CarData SelectedCar => cars[selectedCarIndex];

    public bool CanSelectNextTrack
    {
        get
        {
            int next = selectedTrackIndex + 1;
            return next < tracks.Length && IsTrackUnlocked(next);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        selectedCarIndex = Mathf.Clamp(SaveSystem.GetSelectedCar(), 0, cars.Length - 1);
    }

    public bool IsTrackUnlocked(int index)
    {
        return index >= 0 && index < SaveSystem.GetUnlockedTrackCount();
    }

    public void SelectTrack(int index)
    {
        if (index >= 0 && index < tracks.Length && IsTrackUnlocked(index))
        {
            selectedTrackIndex = index;
        }
    }

    public void SelectCar(int index)
    {
        if (index >= 0 && index < cars.Length)
        {
            selectedCarIndex = index;
            SaveSystem.SetSelectedCar(index);
        }
    }

    public void CompleteTrack(int index)
    {
        int next = index + 1;
        if (next < tracks.Length)
        {
            SaveSystem.SetUnlockedTrackCount(next + 1);
        }
    }

    public void LoadRace()
    {
        LoadScene(RaceSceneName);
    }

    public void LoadMenu()
    {
        LoadScene(MenuSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("Scene '" + sceneName + "' is not in the build settings yet.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}