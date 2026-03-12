using System;
using UnityEngine;

public class DayNightLight_Hyderabad : MonoBehaviour
{
    private Light sceneLight;

    void Start()
    {
        sceneLight = GetComponent<Light>();
    }

    void Update()
    {
        // Get India time
        TimeZoneInfo indiaZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        DateTime hyderabadTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, indiaZone);

        int hour = hyderabadTime.Hour;

        if (hour >= 6 && hour < 18)
        {
            // DAY MODE
            sceneLight.intensity = 3.5f;
            sceneLight.color = new Color(1f, 0.95f, 0.8f); // warm sunlight
            Debug.Log("HYDERABAD DAY MODE");
        }
        else
        {
            // NIGHT MODE
            sceneLight.intensity = 4f;
            sceneLight.color = new Color(0.1f, 0.2f, 0.8f); // blue night
            Debug.Log("HYDERABAD NIGHT MODE");
        }
    }
}