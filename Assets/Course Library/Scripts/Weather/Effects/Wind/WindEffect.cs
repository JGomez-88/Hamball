using UnityEngine;

public class WindEffect : MonoBehaviour
{

    [SerializeField] ParticleSystem[] windParticleSystem;
    private int windDirection;
    float windSpeed;
    [SerializeField] float windForceMultiplier = 100f;
    [SerializeField] private Collider windZoneCollider;
    private WindZone windZone;
    private bool effectEnabled;
    [SerializeField] private PlayerController playerController;

    public delegate void WindEffectToggler(bool active);
    public static event WindEffectToggler OnWindEffectToggled;
    
    void Awake()
    {
        if(!playerController)
        {
            Debug.LogError("WindEffect: PlayerController not set");
        }
        if(!windZoneCollider)
        {
            Debug.LogError("WindEffect: WindZoneCollider not set");
        }

        windZoneCollider.isTrigger = true;
        windZoneCollider.enabled = false;

        windZone = windZoneCollider.gameObject.GetComponent<WindZone>();

        DeactivateWind();
    }

    void OnEnable()
    {
        if(!windZone)
        {
            Debug.LogError("WindEffect: WindZone script not found on WindZone object");
        }
        else
        {
            windZone.OnWindZoneTrigger += ApplyWindForceToPlayer;
        }
    }

    void OnDisable()
    {
        if(windZone)
        {
            windZone.OnWindZoneTrigger -= ApplyWindForceToPlayer;
        }
    }

    private void ApplyWindForceToPlayer(Collider collider)
    {
        if(!effectEnabled || collider.gameObject != playerController.gameObject)
        {
            return;
        }

        if(collider.TryGetComponent<Rigidbody>(out var rb))
        {
            Vector3 windDir = new Vector3(windDirection, 0, 0);
            rb.AddForce(windDir * (windSpeed * windForceMultiplier), ForceMode.Force);
        }
    }

    public void ActivateWind()
    {
        SetWindDirection(GetRandomWindDirection());
        foreach (ParticleSystem ps in windParticleSystem)
        {
            if(!ps.isPlaying)
            {
                ps.Play();
            }
        }
        windZoneCollider.enabled = true;
        effectEnabled = true;
    }

    public void DeactivateWind()
    {
        foreach(ParticleSystem ps in windParticleSystem)
        {
            ps.Stop(withChildren: true, stopBehavior: ParticleSystemStopBehavior.StopEmitting);
        }
        windZoneCollider.enabled = false;
        effectEnabled = false;
    }

    public void SetWindDirection(int direction)
    {
        windDirection = direction;
        foreach(ParticleSystem ps in windParticleSystem)
        {
            ps.transform.rotation = Quaternion.Euler(0, (windDirection * 90) - 90, 0);
        }
    }

    public void SetWindSpeed(float speed)
    {
        if(speed <= 0.25f)
        {
            windSpeed = 0f;
            DeactivateWind();
            return;
        }
        else if(!effectEnabled)
        {
            ActivateWind();
        }

        windSpeed = speed;
        foreach(ParticleSystem ps in windParticleSystem)
        {
            var main = ps.main;
            main.simulationSpeed = speed;
        }

        float windEffectResistance = 1 + (PlayerPrefs.GetInt("playerWindResistance", 0) * 0.1f);
        if(speed >= windEffectResistance)
        {
           OnWindEffectToggled?.Invoke(true);
        }
        else
        {
            OnWindEffectToggled?.Invoke(false);
        }
    }

    public int GetRandomWindDirection()
    {
        return Random.value < 0.5f ? -1 : 1;
    }

    public float GetWindSpeed()
    {
        return windSpeed;
    }

    public int GetWindDirection()
    {
        return windDirection;
    }
}
    

