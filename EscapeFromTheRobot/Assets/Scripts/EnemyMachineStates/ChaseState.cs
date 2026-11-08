using UnityEngine;
using UnityEngine.AI;
using static EnemyController;

public class ChaseState : BaseState
{
    private float initialSpeed;
    private float chaseSpeed => enemyController.chaseSpeed;
    private NavMeshAgent agent;
    private Transform playerTransform;
    public ChaseState(EnemyController enemyController, NavMeshAgent agent,
        Transform playerTransform, float initialSpeed) : base(enemyController)
    {
        this.agent = agent;
        this.playerTransform = playerTransform;
        this.initialSpeed = initialSpeed;
    }

    public override void OnEnter()
    {
        agent.speed = chaseSpeed;
    }

    public override void Update()
    {
        if (playerTransform == null) return;

        agent.SetDestination(playerTransform.position);
    }

    public override void OnExit()
    {
        agent.speed = initialSpeed;
    }
}
