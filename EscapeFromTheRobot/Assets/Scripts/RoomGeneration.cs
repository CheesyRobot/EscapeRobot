using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class RoomGeneration : MonoBehaviour
{
    public int roomsToGenerate = 30;
    public int roomCount = 0;
    [SerializeField]
    private NavMeshSurface navMesh;
    public List<RoomData> RoomPrefabs = new List<RoomData>();
    public List<RoomData> StartRooms = new List<RoomData>();
    public List<RoomData> EndRooms = new List<RoomData>();
    [Tooltip("First is closed door")]
    public List<RoomData> SideRooms = new List<RoomData>();
    public List<RoomData> InstantiatedRooms;
    //public List<GameObject> InstantiatedDoors;
    [SerializeField]
    private GameObject closetPrefab;
    [SerializeField]
    private int maxClosetsPerRoom = 1;
    [SerializeField]
    private GameObject doorPrefab;
    private GameManager gameManager;
    public int retries = 30;
    public int mapRetries = 3;
    public int backupSeed = 2; // In case map generation fails

    void Awake()
    {
        gameManager = GameManager.Instance;
        InstantiatedRooms = new List<RoomData>();
        GenerateMapAndRetry();

        /*
        RoomData inst;
        inst = InstantiateNextRoom(null, StartRooms[0]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[2]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[1]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[0]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[2]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[3]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[4]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[2], false, true);*/
        /*inst = InstantiateNextRoom(inst, RoomPrefabs[5]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[6]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[3], false, false, true);
        inst = InstantiateNextRoom(inst, RoomPrefabs[7]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[8]);
        inst = InstantiateNextRoom(inst, RoomPrefabs[3]);*/

    }

    public void GenerateMapAndRetry() {
        roomCount = 0;
        int g = GenerateRooms();
        for (int map = 0; map < mapRetries && g == -1; map++)
        {
            foreach (RoomData r in InstantiatedRooms)
            {
                Destroy(r.gameObject);
            }
            InstantiatedRooms.Clear();
            roomCount = 0;
            g = GenerateRooms();
        }
        if (g == 0)
        {
            Debug.Log("Finished map generation");

        }
        else
        {
            Debug.Log("Map generation fail, loading backup");
            Random.InitState(backupSeed);
            foreach (RoomData r in InstantiatedRooms)
            {
                Destroy(r.gameObject);
            }
            InstantiatedRooms.Clear();
            roomCount = 0;
            g = GenerateRooms();
        }
        foreach (RoomData r in InstantiatedRooms)
        {
            if (r.mainEntrance)
            {
                GameObject a = Instantiate(doorPrefab, r.mainEntrance);
                r.myEntranceDoor = a.GetComponent<DoorController>();
            }
        }

        if (navMesh != null)
        {
            navMesh.BuildNavMesh();
        }
    }
    public int GenerateRooms()
    {
        RoomData inst;
        int i = 0;
        if (StartRooms.Count > 1)
        {
            i = Random.Range(0, StartRooms.Count);
        }
        inst = InstantiateNextRoom(null, StartRooms[i]);
        while (roomCount < roomsToGenerate - 1)
        {
            i = Random.Range(0, RoomPrefabs.Count);
            inst = InstantiateNextRoom(inst, RoomPrefabs[i]);
            if(inst == null)
            {
                //Debug.Log("First fail " + InstantiatedRooms.Count);

                inst = InstantiatedRooms[InstantiatedRooms.Count - 1];
                i = Random.Range(0, RoomPrefabs.Count);
                inst = InstantiateNextRoom(inst, RoomPrefabs[i]);
            }
            if (inst == null)
            {
                //Debug.Log("Failed to generate a map, retrying....");
                return -1;
            }
        }
        if (EndRooms.Count > 1)
        {
            i = Random.Range(0, StartRooms.Count);
        }
        else i = 0;
        inst = InstantiateNextRoom(inst, EndRooms[i]);
        if (inst == null)
        {
            //Debug.Log("Failed to generate a map, retrying....");
            return -1;
        }

        // Place closets, first in main room then in extra rooms
        foreach(RoomData r in InstantiatedRooms)
        {
            int placeindex = 0;
            int spots = maxClosetsPerRoom;
            spots = Mathf.Clamp(Random.Range(0, maxClosetsPerRoom * 3), 0, maxClosetsPerRoom);
            if(r.objectSpots.Count > 0)
                for (int k = 0; k < spots; k++) {
                    placeindex = Random.Range(0, r.objectSpots.Count);
                    Instantiate(closetPrefab, r.objectSpots[placeindex]);
                }
            foreach(RoomData s in r.extraRoomObjects)
            {
                spots = Mathf.Clamp(Random.Range(0, maxClosetsPerRoom * 3), 0, maxClosetsPerRoom);
                if (s.objectSpots.Count == 0) continue;
                for (int k = 0; k < spots; k++)
                {
                    placeindex = Random.Range(0, s.objectSpots.Count);
                    Instantiate(closetPrefab, s.objectSpots[placeindex]);
                }
            }
        }
        return 0;
    }

    private RoomData InstantiateNextRoom(RoomData lastRoom, RoomData nextRoom)
    {
        if (nextRoom == null) return null;
        RoomData instantiated;
        if (lastRoom == null) {
            instantiated = Instantiate(nextRoom.gameObject, transform.position, transform.rotation).GetComponent<RoomData>();
            instantiated.CalculateBounds();
            InstantiatedRooms.Add(instantiated);
            roomCount++;
            return instantiated;
        }
        instantiated = InstantiateRoomAt(nextRoom, nextRoom.mainEntrance, lastRoom.mainExit);//, invertRoomZ);
        AddExtraRooms(instantiated);
        instantiated.CalculateBounds();
        int intersections = 0;
        int extraCount = 0;
        int roomcnt = RoomPrefabs.Count;
        int c = Random.Range(0, roomcnt);
        for (int i = 0; i < retries; i++)
        {
            intersections = 0;
            foreach (RoomData room in InstantiatedRooms)
            {
                if (instantiated.bounds.Intersects(in room.bounds))
                {
                    //Debug.Log(instantiated.gameObject.name + " intersects with" + room.gameObject.name);
                    intersections++;
                }
            }
            if(intersections == 0) { i = retries; }
            else if(i < retries-1)
            {
                extraCount++;
                //Debug.Log("Retrying");
                Destroy(instantiated.gameObject);
                if((lastRoom.extraRooms != null || lastRoom.extraRooms.Count != 0)&& extraCount < lastRoom.extraRooms.Count)
                {
                    Quaternion q = lastRoom.mainExit.rotation;
                    Vector3 p = lastRoom.mainExit.position;
                    lastRoom.ClearExtraRooms();
                    lastRoom.mainExit.position = lastRoom.extraRooms[extraCount].position;
                    lastRoom.mainExit.rotation = lastRoom.extraRooms[extraCount].rotation;
                    lastRoom.extraRooms[extraCount].rotation = q;
                    lastRoom.extraRooms[extraCount].position = p;
                    instantiated = InstantiateRoomAt(nextRoom, nextRoom.mainEntrance, lastRoom.mainExit);
                    AddExtraRooms(instantiated);
                    instantiated.CalculateBounds();
                    AddExtraRooms(lastRoom);
                    lastRoom.CalculateBounds();
                } else if(nextRoom.type != RoomData.RoomType.End)
                {
                    extraCount = 0;
                    instantiated = InstantiateRoomAt(RoomPrefabs[c], RoomPrefabs[c].mainEntrance, lastRoom.mainExit);
                    c++;
                    if(c >= roomcnt)
                    {
                        c = Random.Range(0, roomcnt);
                    }
                    AddExtraRooms(instantiated);
                    instantiated.CalculateBounds();
                }
                else
                {
                    i = retries;
                }
            }
        }
        if(intersections> 0)
        {
            //Debug.Log("Failed to resolve " + lastRoom.gameObject.name + " and " + instantiated.gameObject.name);
            Destroy(instantiated.gameObject);
            return null;
        }
        roomCount++;
        InstantiatedRooms.Add(instantiated);
        return instantiated;
    }

    /// <summary>
    /// Instantiates any room at a specific entrance point and an exit point of the last room
    /// </summary>
    /// <param name="roomData">The room that's being instantiated</param>
    /// <param name="roomEntrance">The transform of the entrance point to the room</param>
    /// <param name="lastExit">The transform of the last room's exit point</param>
    /// <returns></returns>
    private RoomData InstantiateRoomAt(RoomData roomData, Transform roomEntrance, Transform lastExit, RoomData parent = null)
    {
        Quaternion beginq = lastExit.rotation;
        Vector3 begin = lastExit.position - beginq * roomEntrance.localPosition;
        if (parent != null)
            return Instantiate(roomData.gameObject, begin, beginq, parent.gameObject.transform).GetComponent<RoomData>();
        else
            return Instantiate(roomData.gameObject, begin, beginq).GetComponent<RoomData>();
    }

    private void AddExtraRooms(RoomData roomData) {
        if (roomData.extraRooms != null || roomData.extraRooms.Count > 0)
        {
            foreach (Transform t in roomData.extraRooms)
            {
                RoomData r;
                int i = Random.Range(0, 2);
                if (i > 0)
                {
                    int j = Random.Range(1, SideRooms.Count);
                    r = InstantiateRoomAt(SideRooms[j], SideRooms[j].mainEntrance, t, roomData);
                    roomData.extraRoomObjects.Add(r);
                }
                else
                {
                    r = InstantiateRoomAt(SideRooms[0], SideRooms[0].mainEntrance, t, roomData);
                    roomData.doorObjects.Add(r);
                }
            }
        }
    }

    public List<Transform> GetAllEnemyWaypoints()
    {
        List<Transform> waypoints = new List<Transform>();
        foreach (RoomData r in InstantiatedRooms)
        {
            foreach (Transform t in r.waypoints)
            {
                waypoints.Add(t);
            }
        }
        return waypoints;
    }

    public List<Transform> GetEnemyWaypoints(int startIndex, int endIndex)
    {
        if(startIndex < 0) startIndex = 0;
        if (endIndex >= InstantiatedRooms.Count) endIndex = InstantiatedRooms.Count-1;
        List<Transform> waypoints = new List<Transform>();
        for (int i = startIndex; i <= endIndex; i++)
        {
            RoomData r = InstantiatedRooms[i];
            foreach (Transform t in r.waypoints)
            {
                waypoints.Add(t);
            }
        }
        return waypoints;
    }

    public void DestroyOldRooms(int index)
    {
        if (index < 0) return;
        if (index >= InstantiatedRooms.Count) return;
        for (int i = 0; i <= index; i++)
        {
            RoomData r = InstantiatedRooms[i];
            Destroy(r.gameObject);
        }
        InstantiatedRooms.RemoveRange(0, index+1);
        if (InstantiatedRooms[0].myEntranceDoor != null)
        {
            InstantiatedRooms[0].myEntranceDoor.CloseDoor(true);
        }
    }

    public void UpdateNavMesh()
    {
        navMesh.UpdateNavMesh(navMesh.navMeshData);
    }
}
