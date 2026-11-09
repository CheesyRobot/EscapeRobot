using UnityEngine;

public class Sight : MonoBehaviour
{
    public float detectionInterval = 1.0f;
    private float elapsedTime = 0.0f;
    public float detectionAngle = 45f;
    public float detectionDistance = 100f;
    private bool previouslyDetected = false;

    public float closeDetectionDistance = 2f; // Distance for close detection
    public Transform playerTransform;
    private Vector3 rayDirection;
    [SerializeField]
    private EnemyController enemyController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(enemyController == null)
        {
            Debug.LogWarning("EnemyController is not assigned.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= detectionInterval)
        {
            CheckSight();
            if(previouslyDetected && GameManager.Instance.playerMovement.isHiding)
            {
                enemyController.isHidingPlayerDetected = true;
            }else if (!GameManager.Instance.playerMovement.isHiding)
            {
                enemyController.isHidingPlayerDetected = false;
            }
                elapsedTime = 0.0f;
        }
    }

    void CheckSight()
    {
        if (playerTransform == null) return;
        rayDirection = playerTransform.position - transform.position;

        if (Vector3.Angle(transform.forward, rayDirection) < detectionAngle ||
            rayDirection.magnitude < closeDetectionDistance)
        {
            Physics.Raycast(transform.position, rayDirection, out RaycastHit hit, detectionDistance);
            if (hit.collider == null)
            {
                return;
            }
            if (hit.collider.CompareTag("Player"))
            {
                previouslyDetected = enemyController.isPlayerDetected;
                enemyController.isPlayerDetected = true;
                //Debug.Log("Player detected");
            }
            else
            {
                previouslyDetected = enemyController.isPlayerDetected;
                enemyController.isPlayerDetected = false;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, rayDirection);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, closeDetectionDistance);
        Vector3 frontRay = transform.forward * detectionDistance;
        Vector3 leftRay = Quaternion.AngleAxis(detectionAngle, transform.up) * frontRay;
        Vector3 rightRay = Quaternion.AngleAxis(-detectionAngle, transform.up) * frontRay;
        Debug.DrawRay(transform.position, frontRay, Color.green);
        Debug.DrawRay(transform.position, leftRay, Color.green);
        Debug.DrawRay(transform.position, rightRay, Color.green);

    }
}
