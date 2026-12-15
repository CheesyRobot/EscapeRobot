using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public PlayerMovement playerMovement;
    public EnemyController enemyController;
    public List<Transform> Waypoints = new List<Transform>();
    private void Awake()
    {
        Instance = this;
        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement reference is not set in GameManager.");
        }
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
}
