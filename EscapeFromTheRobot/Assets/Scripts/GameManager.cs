using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public PlayerMovement playerMovement;
    public EnemyController enemyController;
    public RoomGeneration roomGeneration;
    public List<Transform> Waypoints = new List<Transform>();
    public int minEnemyInterval = 4;
    public int maxEnemyInterval = 6;
    public int openedDoors = 0;
    public int nextEnemySpawn = 0;
    private void Awake()
    {
        Instance = this;
        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement reference is not set in GameManager.");
        }
        SetNextEnemySpawn();
    }

    public void RespawnPlayer()
    {
        if (playerMovement == null) return;
        playerMovement.Respawn();
    }

    public void RestartEnemy()
    {
        if (enemyController == null) return;
        enemyController.RestartEnemy();
    }

    public void AddEnemyWaypoint(Transform waypoint)
    {
        if(enemyController.didStart)
            enemyController.AddWaypoint(waypoint);
        else
        {
            Waypoints.Add(waypoint);
        }
    }

    public void EnableEnemy(bool isEnabled)
    {
        enemyController.gameObject.SetActive(isEnabled);
    }

    public void incrementOpenedDoors()
    {
        openedDoors++;
        if (openedDoors >= nextEnemySpawn)
        {
            Debug.Log("Spawning Enemy");
            EnableEnemy(true);
            RestartEnemy();
            SetNextEnemySpawn();
        }
    }

    public void SetNextEnemySpawn()
    {
        int interval = Random.Range(minEnemyInterval, maxEnemyInterval + 1);
        nextEnemySpawn = openedDoors + interval;
    }
}
