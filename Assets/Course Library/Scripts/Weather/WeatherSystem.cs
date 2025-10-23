using UnityEngine;

[RequiredComponent(typeof(WeatherTimer))]
[RequiredComponent(typeof(WeatherState))]
[RequiredComponent(typeof(WeatherEffects))]
public class WeatherSystem : MonoBehaviour
{
    public WeatherTimer weatherTimer;
    public WeatherState weatherState;
    public WeatherEffects weatherEffects;

    void Awake()
    {
        if(weatherTimer == null)
        {
            weatherTimer = GetComponet<WeatherTimer>();
        }
         if(weatherState == null)
        {
            weatherState = GetComponet<WeatherState>();
        }
         if(weatherEffects == null)
        {
            weatherEffects = GetComponet<WeatherEffects>();
        }
        
    }

    void OnEnable()
    {
        weatherTimer.OnTimerExpired += HandleTimerExpired;
        weatherState.OnWeatherChanged += HandleWeatherChanged;
    }

    void OnDisable()
    {
        weatherTimer.OnTimerExpired -= HandleTimerExpired;
    }

    private void HandleTimerExpired()
    {
        weatherState.CycleWeatherState();
    }

    private HandleWeatherChanged(WeatherState.State state)
    {
        weatherEffects.SetWeatherEffect(state);
    }
}
