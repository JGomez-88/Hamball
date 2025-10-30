using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PowerupScript : MonoBehaviour
{
    public enum PowerupType
    {
        SpeedUp = 0,
        SpeedDown = 1,
        MassUp = 2,
        MassDown = 3
    }
    public PowerupType type;
    public float duration = 5f;
    public float multiplier = 2.0f;
    public GameObject visuals;
    
    private bool activated = false;
    private PlayerController player;
    private float modifier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Adds powerup stats to the player
    private void ActivatePowerup()
    {
        switch (type)
        {
            case PowerupType.SpeedUp:
                modifier = player.getOriginalSpeed() * (multiplier - 1f);
                player.rollSpeed += modifier;
                break;
            case PowerupType.SpeedDown:
                modifier = player.rollSpeed - (player.rollSpeed / multiplier);
                player.rollSpeed -= modifier;
                break;
            case PowerupType.MassUp:
                modifier = player.getOriginalMass() * (multiplier - 1f);
                player.getRigidBody().mass += modifier;
                break;
            case PowerupType.MassDown:
                modifier = player.getRigidBody().mass - (player.getRigidBody().mass / multiplier);
                player.getRigidBody().mass -= modifier;
                break;

        }
        Debug.Log(type + " x" + multiplier + " applied");       
    }

    //Removes powerup stats from the player
    private void DeactivatePowerup()
    {
        switch (type)
        {
            case PowerupType.SpeedUp:
                player.rollSpeed -= modifier;
                break;
            case PowerupType.SpeedDown:
                player.rollSpeed += modifier;
                break;
            case PowerupType.MassUp:
                player.getRigidBody().mass -= modifier;
                break;
            case PowerupType.MassDown:
                player.getRigidBody().mass += modifier;
                break;
            
        }
        //Destroy the powerup now
        Debug.Log(type + " x" + multiplier + " removed");   
        Destroy(gameObject);
    }

    //Activates powerup & powerup timer 
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && !activated)
        {
            player = collider.gameObject.GetComponent<PlayerController>();
            ActivatePowerup();
            StartCoroutine(PowerupCountdownRoutine());
            activated = true;
            visuals.SetActive(false); //makes the powerup invisible (don't destroy yet)
        }
    }

    //Powerup countdown timer
    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(duration);
        DeactivatePowerup();
        
    }
}
