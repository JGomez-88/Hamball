using UnityEngine;

public class WeatherManager : MonoBehaviour
{

    [SerializeField] float timer;
    private int currentStateIndex;
    public float[] timesforWeatherStates = new float[7];

    public delegate void TimerExpiredHandler();
    public event TimerExpiredHandler OnTimerExpired;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStateIndex = 0;
        timer = timesforWeatherStates[currentStateIndex];
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if(timer <= 0)
        {
            CycleTimer();
            OnTimerExpired?.Invoke();
        }
    }

    public void CycleTimer()
    {
        SetTimer(currentStateIndex + 1);
    }

    public void SetTimer(int nextStateIndex)
    {
        currentStateIndex = nextStateIndex % timesforWeatherStates.Length;
        timer = timesforWeatherStates[currentStateIndex];
    }

    public void SetTimer(float time)
    {
        timer = time;
    }

    public float GetCurrentTime()
    {
        return timer;
    }
}
