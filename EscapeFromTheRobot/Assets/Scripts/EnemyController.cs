using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    StateMachine stateMachine;

    private NavMeshAgent agent;
    [SerializeField] private List<Transform> Waypoints; // Potential Queue usage when room generation is made

    [Header ("Search Settings")]
    public float searchTime = 5.0f;
    public float wanderRadius = 5f;
    public float maxWanderDistance = 20f; // So enemy doesnt go all the way around to another room

    [Header ("Chase Settings")]
    public float chaseSpeed = 6f;
    private float initialSpeed;

    [SerializeField]
    private Transform playerTransform;
    public bool isPlayerDetected = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        initialSpeed = agent.speed;

        stateMachine = new StateMachine();
        // Declaring states
        var patrolState = new PatrolState(this,agent,Waypoints);
        var chaseState = new ChaseState(this,agent,playerTransform,initialSpeed);
        var searchState = new SearchState(this,agent,playerTransform);

        // Defining transitions
        At(patrolState, chaseState, new FuncPredicate(() => isPlayerDetected));
        At(chaseState, searchState, new FuncPredicate(() => !isPlayerDetected));
        At(searchState, chaseState, new FuncPredicate(() => isPlayerDetected));
        At(searchState, patrolState, new FuncPredicate(() => searchState.elapsedTime >= searchTime));

        stateMachine.SetState(patrolState);
    }

    void At(IState from, IState to, IPredicate condition) => stateMachine.AddTransition(from, to, condition);

    // Transitions that can be added from any state
    void Any(IState to, IPredicate condition) => stateMachine.AddAnyTransition(to, condition);
    void Start()
    {
        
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered enemy trigger. Respawning player.");
            GameManager.Instance.RespawnPlayer();
            isPlayerDetected = false;
        }
    }
}
