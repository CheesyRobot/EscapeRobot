using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            animator.Play("DoorOpen");
            GameManager.Instance.incrementOpenedDoors();
            GetComponent<Collider>().enabled = false;
            if (other.CompareTag("Enemy"))
            {
                Debug.Log("Enemy entered the door, restarting enemy.");
                GameManager.Instance.RestartEnemy();
                GameManager.Instance.EnableEnemy(false);
            }
        }
    }
}
