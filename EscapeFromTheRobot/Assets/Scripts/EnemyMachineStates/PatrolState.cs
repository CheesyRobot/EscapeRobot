using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : BaseState
{
    private NavMeshAgent agent;
    private List<Transform> Waypoints;
    int currentWaypointIndex = 0;
    public PatrolState(EnemyController enemyController, NavMeshAgent agent, List<Transform> waypoints) : base(enemyController)
    {
        this.agent = agent;
        Waypoints = waypoints;
    }
    public override void OnEnter()
    {
        if (Waypoints == null || Waypoints.Count == 0)
        { return; }
        Debug.Log("Patrol entered");
        // Go to last point that the agent was trying to reach
        agent.SetDestination(Waypoints[currentWaypointIndex].position);
        
    }
    public override void Update()
    {
        if (Waypoints == null || Waypoints.Count == 0)
        { return; }

        // Move to next Waypoint if the agent has reached the current one
        if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
        {
            MoveToNextWaypoint();
        }
    }

    private void MoveToNextWaypoint()
    {
        if (Waypoints == null || Waypoints.Count == 0)
        { return; }

        currentWaypointIndex++;
        if (currentWaypointIndex >= Waypoints.Count)
        {
            currentWaypointIndex = 0;
        }

        agent.SetDestination(Waypoints[currentWaypointIndex].position);
    }
}
