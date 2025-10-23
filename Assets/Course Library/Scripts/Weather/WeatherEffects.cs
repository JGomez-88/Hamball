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
    [SerializeField] LightingEffect lightningEffect;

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
                targetWeatherEffectParameters = windyWeatherParametersWeatherParameters;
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
        result.lightingActive = to.lightingActive;
        result.sunRaysActive = to.sunRaysActive;
        return result;
    }

    private void UpdateWeatherEffects(WeatherEffectsParameters weatherEffectsParameters)
    {
        rainEffect.SetSnowIntensity(weatherEffectsParameters.snowEmissionRate, playerMovement);
        rainEffect.SetRainIntensity(weatherEffectsParameters.rainEmissionRate, playerMovement);
        windEffect.SetWindSpeed(weatherEffectsParameters.windSpeed);

        if(weatherEffectsParameters.lightingActive)
        {
            lightingEffect.ActiveLightingEffect();
        }
        else
        {
            lightingEffect.DeactiveLightingEffect();
        }

        if(weatherEffectsParameters.sunRaysActive)
        {
            lightingEffect.ActiveSunnyEffect();
        }
        else
        {
            lightingEffect.DeactiveSunnyEffect();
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

    public LightingEffect GetLightingEffect()
    {
        return lightningEffect;
    }
}
