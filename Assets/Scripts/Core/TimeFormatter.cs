using System.Globalization;
using UnityEngine;

public static class TimeFormatter
{
    public static string Format(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remainder = seconds - minutes * 60f;

        return minutes + ":" + remainder.ToString("00.000", CultureInfo.InvariantCulture);
    }
}