using UnityEngine;
using System.Collections;

public class LightningFlash : MonoBehaviour
{
    [SerializeField] ParticleSystem ps;
    [SerializeField] Animator lightAnimator;
    [SerializeField] string animationName = "Lightning Flash";
    [SerializeField] float playChance = 1f;

    private bool checking = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(ps == null)
        {
            Debug.LogError("ParticleSystem reference is missing");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(checking && ps.particleCount > 0)
        {
            StartCoroutine(CheckParticleSystem());
        }
    }

    IEnumerator CheckParticleSystem()
    {
        checking = false;

        if(Random.value < playChance)
        {
            PlayLightningFlash();
        }

        yield return new WaitForSeconds(ps.main.startLifetime.constantMax);

        checking = true;
    }

    private void PlayLightningFlash()
    {
        lightAnimator.Play(animationName);
    }

    private void OnValidate()
    {
        if(ps == null || lightAnimator == null)
        {
            Debug.LogError("ParticleSystem or Animator is missing on the " + gameObject.name + "GameObject");  
        }
    }
}
