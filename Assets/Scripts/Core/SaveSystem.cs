using UnityEngine;

public static class SaveSystem
{
    private const string BestLapPrefix = "BestLap_";
    private const string UnlockedTracksKey = "UnlockedTracks";
    private const string SelectedCarKey = "SelectedCar";
    private const string VolumeKey = "MasterVolume";

    public static float GetBestLap(string trackKey)
    {
        string key = BestLapPrefix + trackKey;
        return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetFloat(key) : float.MaxValue;
    }

    public static bool TrySaveBestLap(string trackKey, float lapTime)
    {
        if (lapTime >= GetBestLap(trackKey))
        {
            return false;
        }

        PlayerPrefs.SetFloat(BestLapPrefix + trackKey, lapTime);
        PlayerPrefs.Save();
        return true;
    }

    public static int GetUnlockedTrackCount()
    {
        return PlayerPrefs.GetInt(UnlockedTracksKey, 1);
    }

    public static void SetUnlockedTrackCount(int count)
    {
        if (count <= GetUnlockedTrackCount())
        {
            return;
        }

        PlayerPrefs.SetInt(UnlockedTracksKey, count);
        PlayerPrefs.Save();
    }

    public static int GetSelectedCar()
    {
        return PlayerPrefs.GetInt(SelectedCarKey, 0);
    }

    public static void SetSelectedCar(int index)
    {
        PlayerPrefs.SetInt(SelectedCarKey, index);
        PlayerPrefs.Save();
    }

    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VolumeKey, 1f);
    }

    public static void SetVolume(float volume)
    {
        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }

    public static void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}