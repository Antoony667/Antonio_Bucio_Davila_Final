using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using SimpleJSON;

public class WeatherManager : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private WeatherData[] weatherDatas;
    [SerializeField] private UnitType unitType;
    [SerializeField] private Volume globalVolume;
    [SerializeField] private Light directionalLight;
    [SerializeField] private string apiKey = "08ec0161715e187c93ac6af67f6c9ac3";
    [SerializeField] private float updateInterval = 15f;

    private Bloom bloom;
    private ColorAdjustments colorAdjustments;
    private string apiURL;
    private int currentIndex = 0;

    void Start()
    {
        if (globalVolume != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out bloom);
        }

        if (weatherDatas != null && weatherDatas.Length > 0)
        {
            StartCoroutine(WeatherLoop());
        }
    }

    IEnumerator WeatherLoop()
    {
        while (true)
        {
            // Selecciona un lugar aleatorio
            SelectRandomLocation();

            // Configura la URL con el lugar seleccionado
            SetURL(weatherDatas[currentIndex]);

            // Obtiene el clima
            yield return StartCoroutine(RetrieveWeatherData());

            // Espera 15 segundos
            yield return new WaitForSeconds(updateInterval);
        }
    }

    private void SelectRandomLocation()
    {
        if (weatherDatas.Length > 0)
        {
            currentIndex = Random.Range(0, weatherDatas.Length);
            Debug.Log($"Consultando clima para: {weatherDatas[currentIndex].location}");
        }
    }

    public void SetURL(WeatherData data)
    {
        string unitsParam = "";

        switch (unitType)
        {
            case UnitType.Standard:
                unitsParam = "standard";
                break;
            case UnitType.Metric:
                unitsParam = "metric";
                break;
            case UnitType.Imperial:
                unitsParam = "imperial";
                break;
        }

        apiURL = "https://api.openweathermap.org/data/3.0/onecall?" +
                 $"lat={data.latitude}&" +
                 $"lon={data.longitude}&" +
                 $"appid={apiKey}&" +
                 $"units={unitsParam}&" +
                 $"exclude=minutely,hourly,daily,alerts";
    }

    IEnumerator RetrieveWeatherData()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiURL))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error al obtener clima para {weatherDatas[currentIndex].location}: " + request.error);
            }
            else
            {
                Debug.Log($"Clima obtenido para {weatherDatas[currentIndex].location}");
                string rawJson = request.downloadHandler.text;
                DecodeJson(rawJson);
                ChangeWeather();
            }
        }
    }

    private void DecodeJson(string rawJson)
    {
        var jsonData = JSON.Parse(rawJson);

        if (weatherDatas != null && weatherDatas.Length > 0)
        {
            weatherDatas[currentIndex].timezone = jsonData["timezone"].Value;
            weatherDatas[currentIndex].temp = float.Parse(jsonData["current"]["temp"].Value);
            weatherDatas[currentIndex].description = jsonData["current"]["weather"][0]["description"].Value;

            Debug.Log($"[{weatherDatas[currentIndex].location}] Clima: {weatherDatas[currentIndex].description}, Temperatura: {weatherDatas[currentIndex].temp}°");
        }
    }

    private void ChangeWeather()
    {
        float temperature = weatherDatas[currentIndex].temp;
        string description = weatherDatas[currentIndex].description.ToLower();

        if (directionalLight != null)
        {
            if (temperature < 0)
            {
                directionalLight.colorTemperature = 10000f;
                StartCoroutine(ChangeWeatherEffects(-0.3f, 0.2f));
            }
            else if (temperature >= 0 && temperature < 15)
            {
                directionalLight.colorTemperature = 8000f;
                StartCoroutine(ChangeWeatherEffects(-0.1f, 0.4f));
            }
            else if (temperature >= 15 && temperature < 25)
            {
                directionalLight.colorTemperature = 6500f;
                StartCoroutine(ChangeWeatherEffects(0f, 0.6f));
            }
            else if (temperature >= 25 && temperature < 35)
            {
                directionalLight.colorTemperature = 5500f;
                StartCoroutine(ChangeWeatherEffects(0.2f, 0.8f));
            }
            else
            {
                directionalLight.colorTemperature = 4500f;
                StartCoroutine(ChangeWeatherEffects(0.4f, 1f));
            }
        }

        if (description.Contains("rain") || description.Contains("drizzle"))
        {
            StartCoroutine(ChangeWeatherEffects(-0.2f, 0.3f));
        }
        else if (description.Contains("cloud"))
        {
            StartCoroutine(ChangeWeatherEffects(-0.05f, 0.5f));
        }
        else if (description.Contains("clear"))
        {
            StartCoroutine(ChangeWeatherEffects(0.1f, 0.7f));
        }
    }

    IEnumerator ChangeWeatherEffects(float targetExposure, float targetBloom)
    {
        float duration = 2f;
        float time = 0f;

        float startExposure = colorAdjustments != null ? colorAdjustments.postExposure.value : 0f;
        float startBloom = bloom != null ? bloom.intensity.value : 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            if (colorAdjustments != null)
                colorAdjustments.postExposure.value = Mathf.Lerp(startExposure, targetExposure, t);

            if (bloom != null)
                bloom.intensity.value = Mathf.Lerp(startBloom, targetBloom, t);

            yield return null;
        }
    }

    public float GetCurrentTemperature()
    {
        if (weatherDatas != null && weatherDatas.Length > 0)
            return weatherDatas[currentIndex].temp;
        return 0f;
    }

    public string GetCurrentDescription()
    {
        if (weatherDatas != null && weatherDatas.Length > 0)
            return weatherDatas[currentIndex].description;
        return "Desconocido";
    }

    public string GetCurrentLocation()
    {
        if (weatherDatas != null && weatherDatas.Length > 0)
            return weatherDatas[currentIndex].location;
        return "Ninguno";
    }

    [System.Serializable]
    public struct WeatherData
    {
        public string location;
        public float latitude;
        public float longitude;
        public string timezone;
        public float temp;
        public string description;
    }

    public enum UnitType
    {
        Standard,
        Metric,
        Imperial
    }
}