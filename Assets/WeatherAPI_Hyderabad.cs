using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class WeatherAPI_Hyderabad : MonoBehaviour
{
    public GameObject weatherTextObject;

    // Hyderabad, India coordinates
    string url = "https://api.openweathermap.org/data/2.5/weather?lat=17.3850&lon=78.4867&APPID=ef455111a4f3b4ac1785adcbff170225&units=metric";

    void Start()
    {
        Debug.Log("Hyderabad Weather Started");

        // update every 10 minutes
        InvokeRepeating("GetDataFromWeb", 2f, 600f);
    }

    void GetDataFromWeb()
    {
        StartCoroutine(GetRequest(url));
    }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log("Error: " + webRequest.error);
            }
            else
            {
                Debug.Log("Received: " + webRequest.downloadHandler.text);

                int startTemp = webRequest.downloadHandler.text.IndexOf("temp", 0);
                int endTemp = webRequest.downloadHandler.text.IndexOf(",", startTemp);
                double tempC = float.Parse(webRequest.downloadHandler.text.Substring(startTemp + 6, (endTemp - startTemp - 6)));

                int easyTempC = Mathf.RoundToInt((float)tempC);

                int startConditions = webRequest.downloadHandler.text.IndexOf("main", 0);
                int endConditions = webRequest.downloadHandler.text.IndexOf(",", startConditions);

                string conditions = webRequest.downloadHandler.text.Substring(startConditions + 7, (endConditions - startConditions - 8));

                weatherTextObject.GetComponent<TextMeshPro>().text =
                    easyTempC.ToString() + "°C\n" + conditions;
            }
        }
    }

    void Update()
    {

    }
}