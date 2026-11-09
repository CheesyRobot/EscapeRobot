using UnityEngine;
using UnityEngine.AI;

public class SearchState : BaseState
{
    private NavMeshAgent agent;
    private float initialSpeed => enemyController.initialSpeed;
    private float searchSpeed => enemyController.searchSpeed;
    private float wanderRadius => enemyController.wanderRadius;
    private float minRandom => enemyController.minRandom;
    private float maxRandom => enemyController.maxRandom;
    private float maxWanderDistance => enemyController.maxWanderDistance;
    private float initialDistance;
    public float elapsedTime = 0.0f;
    private Transform playerTransform;
    public SearchState(EnemyController enemyController, NavMeshAgent agent, Transform playerTransform) : base(enemyController)
    {
        this.agent = agent;
        this.playerTransform = playerTransform;
    }

    public override void OnEnter()
    {
        Debug.Log("Search enteredd");
        agent.speed = searchSpeed;
    }

    public override void Update()
    {
        elapsedTime += Time.deltaTime;
        if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending || agent.remainingDistance-initialDistance > maxWanderDistance)
        {
            Vector3 nextPos = Random.insideUnitSphere * wanderRadius + agent.transform.position;
            // Steer agent towards the player with some randomness
            nextPos += Random.Range(minRandom, maxRandom) * (playerTransform.position-agent.transform.position);
            agent.SetDestination(nextPos);
            initialDistance = agent.remainingDistance;
        }
    }

    public override void OnExit()
    {
        //Debug.Log("Search exited");
        elapsedTime = 0.0f;
        agent.speed = initialSpeed;
    }
}
