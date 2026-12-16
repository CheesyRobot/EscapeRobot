using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class RoomData : MonoBehaviour
{
    public enum RoomType
    {
        Main,
        Start,
        End,
        Side
    }
    public RoomType type = RoomType.Main;
    public Transform mainExit;
    public Transform mainEntrance;
    public List<Transform> extraRooms;
    public List<Transform> waypoints;
    public List<Transform> objectSpots;
    public List<RoomData> extraRoomObjects = new List<RoomData>();
    public List<RoomData> doorObjects = new List<RoomData>();
    public Bounds bounds;
    public DoorController myEntranceDoor;
    /*private NavMeshSurface navMesh;

    public void Start()
    {
        navMesh = GetComponentInChildren<NavMeshSurface>();
        if (navMesh == null) return;
        navMesh.BuildNavMesh();
    }*/

    public void CalculateBounds()
    {
        Physics.SyncTransforms();
        var totalBounds = GetComponentInChildren<Collider>().bounds;
        var colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders) totalBounds.Encapsulate(col.bounds);
        totalBounds.Expand(-0.1f);
        bounds = totalBounds;
    }

    public void CalculateExtrasBounds()
    {
        foreach (RoomData r in extraRoomObjects)
        {
            if (r.gameObject.name == "SideDoor(Clone)") continue;
            var colliders = r.gameObject.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders) bounds.Encapsulate(col.bounds);
        }
    }

    public void ClearExtraRooms()
    {
        foreach(RoomData r in extraRoomObjects)
        {
            Destroy(r.gameObject);
        }
        foreach (RoomData r in doorObjects)
        {
            Destroy(r.gameObject);
        }
        extraRoomObjects.Clear();
        doorObjects.Clear();
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
    }
}
