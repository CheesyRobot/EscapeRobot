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
    public int enemyDoorCounter = 0;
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
        roomGeneration.GenerateMapAndRetry();
        if (playerMovement == null) return;
        playerMovement.Respawn();
        openedDoors = 0;
        SetNextEnemySpawn();
        enemyDoorCounter = 0;
        enemyController.RestartEnemy();
        EnableEnemy(false);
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

    public List<Transform> GetWaypoints()
    {
        return roomGeneration.GetEnemyWaypoints(openedDoors-3, roomGeneration.roomsToGenerate-1);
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
            enemyDoorCounter = 0;
            SetNextEnemySpawn();
            if(enemyController.gameObject.activeSelf == true) return;
            Debug.Log("Spawning Enemy");
            EnableEnemy(true);
            RestartEnemy();
        }
    }

    public void incrementEnemyDoorCounter()
    {
        enemyDoorCounter++;
        if (enemyDoorCounter >= 3)
        {
            RestartEnemy();
            EnableEnemy(false);
        }
    }

    public void SetNextEnemySpawn()
    {
        int interval = Random.Range(minEnemyInterval, maxEnemyInterval + 1);
        nextEnemySpawn = openedDoors + interval;
    }
}
