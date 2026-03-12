using System;
using UnityEngine;

public class DayNightLight : MonoBehaviour
{
    private Light sceneLight;

    void Start()
    {
        sceneLight = GetComponent<Light>();
    }

    void Update()
    {
        // Get Miami timezone
        TimeZoneInfo miamiZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

        DateTime miamiTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, miamiZone);

        int hour = miamiTime.Hour;

        if (hour >= 6 && hour < 18)
        {
            // DAY MODE
            sceneLight.intensity = 3.5f;
            sceneLight.color = new Color(1f, 0.95f, 0.8f);
            Debug.Log("MIAMI DAY MODE");
        }
        else
        {
            // NIGHT MODE
            sceneLight.intensity = 4f;
            sceneLight.color = new Color(0.1f, 0.2f, 0.8f);
            Debug.Log("MIAMI NIGHT MODE");
        }
    }
}