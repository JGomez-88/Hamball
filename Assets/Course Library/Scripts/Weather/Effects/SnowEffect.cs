using UnityEngine;

public class SnowEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps;
    private ParticleSystem.EmissionModule emissionModule;

    [SerializeField] private PlayerController playerController;

    [SerializeField] private float maxDrag = 2.5f;
    [SerializeField] private float minDrag = 0.2f;
    [SerializeField] private float maxSpeedMultiplier = 0.35f;

    private float snowIntensity;

    void Awake()
    {
        emissionModule = ps.emission;

        if(!playerController)
        {
            Debug.LogError("SnowEffect: PlayerController reference missing");
        }
    }

    public void SetSnowIntensity(float intensity)
    {
        if(intensity <= 0)
        {
            DeactivateSnowEffect();
            ResetPlayerMovement();
            snowIntensity = 0f;
            return;
        }

        snowIntensity = intensity;

        if(!ps.isPlaying)
        {
            ActivateSnowEffect();
        }

        emissionModule.rateOverTime = snowIntensity;

        ApplySnowResistance();
    }

    private void ApplySnowResistance()
    {
        if(!playerController)
        {
            return;
        }

        Rigidbody rb = playerController.GetComponent<Rigidbody>();

        float dragValue = Mathf.Lerp(minDrag, maxDrag, snowIntensity / 100f);
        rb.linearDamping = dragValue;

        float speedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, snowIntensity / 100f);
        playerController.rollSpeed = playerController.GetOriginalRollSpeed() * speedMultiplier;

        float lerpMultiplier = Mathf.Lerp(0.4f, 0.25f, snowIntensity / 100f);
        playerController.SetLerpFactor(lerpMultiplier);
    }

    private void ResetPlayerMovement()
    {
        if(!playerController)
        {
            return;
        }

        Rigidbody rb = playerController.GetComponent<Rigidbody>();
        rb.linearDamping = 0f;
        playerController.rollSpeed = playerController.GetOriginalRollSpeed();
        playerController.SetLerpFactor(0.4f);
    }

    public void ActivateSnowEffect()
    {
        if(!ps.isPlaying)
        {
            ps.Play();
        }
    }

    public void DeactivateSnowEffect()
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
