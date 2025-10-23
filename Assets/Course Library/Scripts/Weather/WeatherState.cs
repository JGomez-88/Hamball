using UnityEngine;

public class WeatherState : MonoBehaviour
{
    private int currentStateIndex;
    public static State currentWeatherState;
    public delegate void WeatherChangedHandler(State state);
    public event WeatherChangedHandler OnWeatherChanged;

    public enum State
    {
        Sunny,
        Windy,
        Snowy,
        Rainy,
        Stormy,
    }

    public State[] WeatherStateOrder = new State[]
    {
        State.Sunny,
        State.Windy,
        State.Snowy,
        State.Rainy,
        State.Stormy,
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStateIndex = 0;
        currentWeatherState = WeatherStateOrder[currentStateIndex];
    }

    public State GetCurrentWeatherState()
    {
        return WeatherStateOrder[currentStateIndex];
    }

    public void CycleWeatherState()
    {
        currentStateIndex = (currentStateIndex + 1) % WeatherStateOrder.Length;
        currentWeatherState = WeatherStateOrder[currentStateIndex];

        OnWeatherChanged?.Invoke(currentWeatherState);
    }

    public int GetNextWeatherStateIndex()
    {
        return (currentStateIndex + 1) % WeatherStateOrder.Length;
    }

    
}
