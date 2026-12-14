using System.Collections.Generic;
using UnityEngine;

public class RoomData : MonoBehaviour
{
    public Transform mainExit;
    public Transform mainEntrance;
    public List<Transform> extraRooms;
    public List<Transform> waypoints;
    public List<RoomData> extraRoomObjects = new List<RoomData>();

    void Start()
    {
        
    }
}
