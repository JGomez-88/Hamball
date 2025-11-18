using UnityEngine;

public class RainEffect : MonoBehaviour
{
   [SerializeField] ParticleSystem ps;
   private ParticleSystem.EmissionModule emissionModule;

   public delegate void RainIntensity();
   public static event RainIntensity OnRainIntensityLimitReached;
   public static event RainIntensity OnRainIntensityDroppedBelowLimit;   
   
   private float rainIntensity;
   private float flyRainIntensityLimit = 45f;
   private bool intenseRaining = false;

   [SerializeField] private PlayerController playerController;
   [SerializeField] private float maxSlipperiness = 0.2f;
   [SerializeField] private float minSlipperiness = 0.4f;

   void Awake()
   {
    emissionModule = ps.emission;
    if(!playerController)
    {
        Debug.LogError("RainEffect: PlayerController reference missing");
    }
   }

   public void SetRainIntensity(float intensity)
   {
    if(intensity <= 0)
    {
        DeactivateRainEffect();
        SetPlayerSlipperiness(minSlipperiness);
        return;
    }

    else if(!ps.isPlaying)
    {
        ActivateRainEffect();
    }

    rainIntensity = intensity;
    emissionModule.rateOverTime = rainIntensity;

    float slipperiness = Mathf.Lerp(minSlipperiness, maxSlipperiness, Mathf.InverseLerp(0, flyRainIntensityLimit, rainIntensity));
    SetPlayerSlipperiness(slipperiness);

    if(rainIntensity > flyRainIntensityLimit)
    {
        if(!intenseRaining)
        {
            intenseRaining = true;
            OnRainIntensityLimitReached?.Invoke();
        }
    }

    else if(rainIntensity <= flyRainIntensityLimit)
    {
        if(intenseRaining)
        {
            intenseRaining = false;
            OnRainIntensityDroppedBelowLimit?.Invoke();
        }
    }
   }

   private void SetPlayerSlipperiness(float value)
   {
    if(playerController != null)
    {
        playerController.SetLerpFactor(value);
    }
   }

   public void ActivateRainEffect()
   {
    if(!ps.isPlaying)
    {
        ps.Play();
    }
   }

   public void DeactivateRainEffect()
   {
    ps.Stop(withChildren: true, stopBehavior: ParticleSystemStopBehavior.StopEmitting);
   }
}
