using UnityEngine;
using TMPro;

public class WeatherSceneChanger_Hyderabad : MonoBehaviour
{
    public TMP_Text weatherText;
    public GameObject clouds;
    public ParticleSystem rain;

    void Update()
    {
        if (weatherText == null || clouds == null || rain == null)
            return;

        string currentWeather = weatherText.text.ToLower();

        // reset scene
        clouds.SetActive(false);

        if (rain.isPlaying)
            rain.Stop();

        // weather conditions
        if (currentWeather.Contains("rain"))
        {
            if (!rain.isPlaying)
                rain.Play();
        }
        else if (currentWeather.Contains("cloud"))
        {
            clouds.SetActive(true);
        }
    }
}