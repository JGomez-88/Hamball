using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] ParticleSystem[] windParticleSystem;
    private int windDirection;
    float windSpeed;
    [SerializeField] float windForceMultiplier = 100f;
    [SerializeField] private Collider2D windZoneCollider;
    private WindZone windZone;
    private bool effectEnabled;
    [SerializeField] PlayerMovemet playermovement;

    public delegate void WindEffectTrigger(bool active);
    public static event WindEffectToggler OnWindEffectToggled;
    
    void Awake()
    {
        if(!playerMovement)
        {
            Debug.LogError("WindEffect: PlayerMovement not set");
        }
        if(!windZoneCollider)
        {
            Debug.LogError("WindEffect: WindZoneCollider not set");
        }

        windZoneCollider.isTrigger = true;
        windZoneCollider.enabled = true;

        windZone = windZoneCollider.gameObject.GetComponet<WindZone>();

        DeactiveWind();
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

    private void ApplyWindForceToPlayer(Collider2D collider2D)
    {
        if(collider2D.gameObject == playerMovement.gameObject && playerMovement.GetIsWallJumping() || player.GetIsDashing())
        {
            return;
        }

        if(effectEnabled && collider2D.TryGetComponent<RigidBody2D>(out var rb))
        {
            rb.AddForce(new Vector2(windDirection, 0) * (windSpeed * windForceMultiplier), ForceMode2D.Force);
        }
    }

    public ActiveWind()
    {
        SetWindDirection(GetRandomDirection());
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

    public void DeactiveWind()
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
            ps.transform.rotation = Quaternion.Euler(0, (wind * 90) - 90, 0);
        }
    }

    public SetWindSpeed(float speed)
    {
        if(speed <= .025f)
        {
            windSpeed = 0f;
            DeactiveWind();
            return;
        }
        else if(!effectEnabled)
        {
            ActiveWind();
        }

        windSpeed = speed;
        foreach(ParticleSystem ps in windParticleSystem)
        {
            ParticleSystem.MainModule main = ps.main;
            main.simulationSpeed = speed;
        }

        float windEffectResistance = 1 + (PlayerPrefs.GetInt("playerWindResistance", 0) * 0.1f);
        if(speed >= windEffectResistance)
        {
`           OnWindEffectToggled?.Invoke(true);
        }
        else
        {
            OnWindEffectToggled?.Invoke(false);
        }
    }

    public GetRandomWindDirection()
    {
        return Random.value < 0.5f ? -1 : 1;
    }

    public float GetWindSpeed()
    {
        return windSpeed;
    }
}
    

