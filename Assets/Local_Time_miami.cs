using UnityEngine;
using TMPro;
using System;

public class LocalTimeMiami : MonoBehaviour
{
    public GameObject timeTextObject;

    void Start()
    {
        // update every second so the clock moves
        InvokeRepeating("UpdateTime", 1f, 1f);
    }

    void UpdateTime()
    {
        // Get Eastern Time (Miami)
        TimeZoneInfo easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

        DateTime miamiTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, easternZone);

        string formattedTime = miamiTime.ToString("hh:mm tt");

        timeTextObject.GetComponent<TextMeshPro>().text = "Local Time\n" + formattedTime;
    }
}