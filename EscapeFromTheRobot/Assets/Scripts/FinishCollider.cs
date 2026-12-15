using UnityEngine;

public class FinishCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player finished session");
            GameManager.Instance.EnableEnemy(false);
        }
    }
}
