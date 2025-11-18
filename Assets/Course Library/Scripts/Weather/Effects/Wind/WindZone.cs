using UnityEngine;
[RequireComponent(typeof(Collider))]

public class WindZone : MonoBehaviour
{
   public delegate void WindZoneTrigger(Collider other);
   public event WindZoneTrigger OnWindZoneTrigger;
   private bool playerInside = false;
   private Collider playerCollider;

   void OnEnable()
   {
     WindEffect.OnWindEffectToggled += ToggleWindZone;
   }

   void OnDisable()
   {
     WindEffect.OnWindEffectToggled -= ToggleWindZone;
   }
   
   void FixedUpdate()
   {
     if(playerInside && playerCollider != null)
     {
        OnWindZoneTrigger?.Invoke(playerCollider);
     }
   }

   private void OnTriggerStay(Collider other)
   {
     if(other.CompareTag("Player"))
     {
        playerInside = true;
        playerCollider = other;
     }
   }

    private void OnTriggerExit(Collider other)
   {
     if(other.CompareTag("Player"))
     {
        playerInside = false;
        playerCollider = null;
     }
   }

   public void ToggleWindZone(bool active)
   {
     GetComponent<Collider>().enabled = active;
   }
}
