using UnityEngine;
using TMPro;
using System;

public class LocalTimeHyderabad : MonoBehaviour
{
    public GameObject timeTextObject;

    void Start()
    {
        // update every second so the clock moves
        InvokeRepeating("UpdateTime", 1f, 1f);
    }

    void UpdateTime()
    {
        // Get India Standard Time (Hyderabad)
        TimeZoneInfo indiaZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        DateTime hyderabadTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, indiaZone);

        string formattedTime = hyderabadTime.ToString("hh:mm tt");

        timeTextObject.GetComponent<TextMeshPro>().text = "Local Time\n" + formattedTime;
    }
}