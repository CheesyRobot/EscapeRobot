using UnityEngine;

public class DangerCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered danger trigger. Respawning player.");
            GameManager.Instance.RespawnPlayer();
        }
    }
}
