using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    StateMachine stateMachine;

    private NavMeshAgent agent;
    public List<Transform> Waypoints = new List<Transform>(); // Potential Queue usage when room generation is made

    [Header ("Search Settings")]
    [Tooltip("How much to steer away from player when searching")]
    [Range(-1,0)]
    public float minRandom = -0.2f;
    [Tooltip("How much to steer closer to player when searching")]
    [Range(0, 1)]
    public float maxRandom = 0.5f;
    public float searchSpeed = 5f;
    public float searchTime = 5.0f;
    public float wanderRadius = 5f;
    public float maxWanderDistance = 20f; // So enemy doesnt go all the way around to another room

    [Header ("Chase Settings")]
    public float chaseSpeed = 6f;
    public float initialSpeed { get; private set; }

    [SerializeField]
    private Transform playerTransform;
    public bool isPlayerDetected = false;
    public bool isHidingPlayerDetected = false;

    bool restartEnemy = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        initialSpeed = agent.speed;

        stateMachine = new StateMachine();
        // Declaring states
        var patrolState = new PatrolState(this,agent);
        var chaseState = new ChaseState(this,agent,playerTransform);
        var searchState = new SearchState(this,agent,playerTransform);

        // Defining transitions
        At(patrolState, chaseState, new FuncPredicate(() => isPlayerDetected));
        At(chaseState, searchState, new FuncPredicate(() => !isPlayerDetected && !isHidingPlayerDetected));
        At(searchState, chaseState, new FuncPredicate(() => isPlayerDetected));
        At(searchState, patrolState, new FuncPredicate(() => searchState.elapsedTime >= searchTime));
        // Sets off after bool restartEnemy is true, then the function sets it back to false
        Any(patrolState, new FuncPredicate(ResetRestartEnemyBool));
        stateMachine.SetState(patrolState);

    }

    void At(IState from, IState to, IPredicate condition) => stateMachine.AddTransition(from, to, condition);

    // Transitions that can be added from any state
    void Any(IState to, IPredicate condition) => stateMachine.AddAnyTransition(to, condition);
    void Start()
    {
        Waypoints = GameManager.Instance.Waypoints;
        if (playerTransform == null)
        {
            Debug.LogWarning("playerTransform is not assigned.");
        }
        if (Waypoints == null || Waypoints.Count == 0)
        {
            Debug.LogWarning("Waypoints list is empty or not assigned.");
        }
    }


    void Update()
    {
        stateMachine.Update();
        
    }

    void FixedUpdate()
    {
        stateMachine.FixedUpdate();

    }

    public void RestartEnemy()
    {
        isPlayerDetected = false;
        isHidingPlayerDetected = false;
        restartEnemy = true;
    }

    bool ResetRestartEnemyBool()
    {
        bool returnBool = restartEnemy;
        if (restartEnemy)
        {
            restartEnemy = false;
        }
        return returnBool;
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("touched " + other.name);
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered enemy trigger. Respawning player.");
            GameManager.Instance.RespawnPlayer();
            RestartEnemy();
        }
        if(isHidingPlayerDetected)
        {
            if (other.CompareTag("Hiding"))
            {
                Debug.Log("Player found. Respawning player.");
                GameManager.Instance.RespawnPlayer();
                RestartEnemy();
            }
        }
    }

    public void AddWaypoint(Transform waypoint)
    {
        Waypoints.Add(waypoint);
    }
}
