using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    StateMachine stateMachine;
    GameManager gameManager;
    public AudioClip chaseSound;
    private AudioSource audioSource;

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
    PatrolState patrolState;
    ChaseState chaseState;
    SearchState searchState;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        gameManager = GameManager.Instance;
        agent = GetComponent<NavMeshAgent>();
        initialSpeed = agent.speed;

        stateMachine = new StateMachine();
        // Declaring states
        patrolState = new PatrolState(this,agent);
        chaseState = new ChaseState(this,agent,playerTransform);
        searchState = new SearchState(this,agent,playerTransform);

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
        if (!this.didAwake) return;
        isPlayerDetected = false;
        isHidingPlayerDetected = false;
        ReplaceEnemyWaypoints(gameManager.GetWaypoints());
        patrolState.currentWaypointIndex = 0;
        if(Waypoints.Count != 0)
            agent.Warp(Waypoints[0].position);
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
            if(gameManager.playerMovement.isHiding)
            {
                Debug.Log("Player is hiding. Enemy cannot detect.");
                return;
            }
            Debug.Log("Player entered enemy trigger. Respawning player.");
            gameManager.RespawnPlayer();
            RestartEnemy();
        }
        if(isHidingPlayerDetected)
        {
            if (other.CompareTag("Hiding"))
            {
                Debug.Log("Player found. Respawning player.");
                gameManager.RespawnPlayer();
                RestartEnemy();
            }
        }
    }

    public void AddWaypoint(Transform waypoint)
    {
        Waypoints.Add(waypoint);
    }

    public void ReplaceEnemyWaypoints(List<Transform> waypoints)
    {
        Waypoints.Clear();
        Waypoints.AddRange(waypoints);
    }
    public void RemoveWaypointAt(int index)
    {
        if(Waypoints == null || Waypoints.Count == 0 || index < 0 || index >= Waypoints.Count){
            return;}
        Waypoints.RemoveAt(index);
    }

    public void PlayChaseSound()
    {
        audioSource.PlayOneShot(chaseSound);
    }
}
