using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class KillFloor : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameOverScreen gameOver; // <-- DRAG GameOverPanel here

    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.gameObject;
        Debug.Log($"[KillFloor] TriggerEnter by {root.name} (tag={root.tag})");

        if (!root.CompareTag(playerTag)) return;
        if (!gameOver)
        {
            Debug.LogError("[KillFloor] 'gameOver' reference not set. Drag your GameOverPanel here.");
            return;
        }

        gameOver.Show();
    }
}
