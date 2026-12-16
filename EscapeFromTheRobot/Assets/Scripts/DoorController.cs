using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            if (other.CompareTag("Enemy"))
            {
                GameManager.Instance.incrementEnemyDoorCounter();
                if (GameManager.Instance.enemyDoorCounter > 1) return;
            }
            animator.Play("DoorOpen");
            GetComponent<AudioSource>().Play();
            GameManager.Instance.incrementOpenedDoors();
            GetComponent<Collider>().enabled = false;
        }
    }

    public void CloseDoor(bool closeDoor)
    {
        if (closeDoor)
        {
            animator.Play("Door");
        }
        else
        {
            animator.Play("DoorOpen");
        }
     }
}
