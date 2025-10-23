using UnityEngine;
using System;

[Serializable]
public class WeatherEffectsParameters
{
 
    [Range(0, 1000)] public float rainEmissionRate;
    [Range(0, 1000)] public float snowEmissionRate;
    [Range(0, 1000)] public float windSpeed;
    public bool lightningActive;
    public bool sunRaysActive;
}
