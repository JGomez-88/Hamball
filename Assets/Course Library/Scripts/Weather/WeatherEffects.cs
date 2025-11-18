using UnityEngine;
using System.Collections;

public class WeatherEffects : MonoBehaviour
{
    private WeatherEffectsParameters currentWeatherEffectParameters;
    private WeatherEffectsParameters targetWeatherEffectParameters;

    [SerializeField] WeatherEffectsParameters sunnyWeatherParameters;
    [SerializeField] WeatherEffectsParameters windyWeatherParameters;
    [SerializeField] WeatherEffectsParameters snowyWeatherParameters;
    [SerializeField] WeatherEffectsParameters rainyWeatherParameters;
    [SerializeField] WeatherEffectsParameters stormyWeatherParameters;

    [SerializeField] SunnyEffect sunnyEffect;
    [SerializeField] WindEffect windEffect;
    [SerializeField] RainEffect rainEffect;
    [SerializeField] SnowEffect snowEffect;
    [SerializeField] LightningEffect lightningEffect;

    [SerializeField] PlayerController player;

    void Awake()
    {
        currentWeatherEffectParameters = sunnyWeatherParameters;
        targetWeatherEffectParameters = new WeatherEffectsParameters();
    }

     void Start()
    {
        SetWeatherEffect(WeatherState.State.Sunny);
    }

    public void SetWeatherEffect(WeatherState.State weatherState)
    {
        switch(weatherState)
        {
            case WeatherState.State.Sunny:
                targetWeatherEffectParameters = sunnyWeatherParameters;
                break;
            
            case WeatherState.State.Windy:
                targetWeatherEffectParameters = windyWeatherParameters;
                break;

            case WeatherState.State.Snowy:
                targetWeatherEffectParameters = snowyWeatherParameters;
                break;

            case WeatherState.State.Rainy:
                targetWeatherEffectParameters = rainyWeatherParameters;
                break;

            case WeatherState.State.Stormy:
                targetWeatherEffectParameters = stormyWeatherParameters;
                break;
        }

        StartCoroutine(TransitionToNextEffect());
    }

    private IEnumerator TransitionToNextEffect()
    {
        float transitionTime = 3f;
        float elapsedTime = 0;

        WeatherEffectsParameters startWeatherEffectsParameters = currentWeatherEffectParameters;

        while(elapsedTime < transitionTime)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / transitionTime);

            currentWeatherEffectParameters = LerpWeatherEffectParameters(startWeatherEffectsParameters, targetWeatherEffectParameters, t);
            UpdateWeatherEffects(currentWeatherEffectParameters);
            yield return null;
        }

        currentWeatherEffectParameters = targetWeatherEffectParameters;
        UpdateWeatherEffects(currentWeatherEffectParameters);
    }

    private WeatherEffectsParameters LerpWeatherEffectParameters(WeatherEffectsParameters from, WeatherEffectsParameters to, float t)
    {
        WeatherEffectsParameters result = new WeatherEffectsParameters();
        result.rainEmissionRate = Mathf.Lerp(from.rainEmissionRate, to.rainEmissionRate, t);
        result.snowEmissionRate = Mathf.Lerp(from.snowEmissionRate, to.snowEmissionRate, t);
        result.windSpeed = Mathf.Lerp(from.windSpeed, to.windSpeed, t);
        result.lightningActive = to.lightningActive;
        result.sunRaysActive = to.sunRaysActive;
        return result;
    }

    private void UpdateWeatherEffects(WeatherEffectsParameters weatherEffectsParameters)
    {
        snowEffect.SetSnowIntensity(weatherEffectsParameters.snowEmissionRate);
        rainEffect.SetRainIntensity(weatherEffectsParameters.rainEmissionRate);
        windEffect.SetWindSpeed(weatherEffectsParameters.windSpeed);

        if(weatherEffectsParameters.lightningActive)
        {
            lightningEffect.ActivateLightningEffect();
        }
        else
        {
            lightningEffect.DeactivateLightningEffect();
        }

        if(weatherEffectsParameters.sunRaysActive)
        {
            sunnyEffect.ActivateSunnyEffect();
        }
        else
        {
            sunnyEffect.DeactivateSunnyEffect();
        }

        ApplyWeatherToPlayer(weatherEffectsParameters);
    }

    private void ApplyWeatherToPlayer(WeatherEffectsParameters weather)
    {
        if(player == null)
        {
            return;
        }

        float slipperiness = 5f;

        if(weather.rainEmissionRate > 0)
        {
            slipperiness = Mathf.Lerp(0.4f, 0.22f, weather.rainEmissionRate / 100f);
        }

        if(weather.snowEmissionRate > 0)
        {
            slipperiness = Mathf.Lerp(slipperiness, 0.18f, weather.snowEmissionRate / 100f);
        }

        player.SetLerpFactor(slipperiness);

        if(weather.windSpeed > 1.5f)
        {
            player.rollSpeed = Mathf.Lerp(5f, 3.5f, weather.windSpeed / 3f);
        }

        else
        {
            player.rollSpeed = 5f;
        }
        
    } 

    public WeatherEffectsParameters GetCurrentWeatherEffectParameters()
    {
        return currentWeatherEffectParameters;
    }

    public SunnyEffect GetSunnyEffect()
    {
        return sunnyEffect;
    }

    public WindEffect GetWindEffect()
    {
        return windEffect;
    }

    public RainEffect GetRainEffect()
    {
        return rainEffect;
    }

    public SnowEffect GetSnowEffect()
    {
        return snowEffect;
    }

    public LightningEffect GetLightningEffect()
    {
        return lightningEffect;
    }
}
