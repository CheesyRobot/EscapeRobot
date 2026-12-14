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
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.Instance;
        InstantiatedRooms = new List<RoomData>();
        RoomData instantiated;
        //Instantiate(StartRooms[0], transform, false);
        instantiated = InstantiateNextRoom(null, StartRooms[0]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[2]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[1]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[0]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[2]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[3]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[4]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[2], false, true);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[5]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[6]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[3], false, true);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[7]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[8]);
        instantiated = InstantiateNextRoom(instantiated, RoomPrefabs[3]);
        if (navMesh != null)
        {
            navMesh.BuildNavMesh();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private RoomData InstantiateNextRoom(RoomData lastRoom, RoomData nextRoom, bool invertRoomX = false, bool invertRoomZ = false)
    {
        if (nextRoom == null) return null;
        roomCount++;
        RoomData instantiated;
        if (invertRoomX) { nextRoom.transform.localScale = new Vector3(-1, 1, 1); }
        if (invertRoomZ) { nextRoom.transform.localScale = new Vector3(1, 1, -1); }
        if (lastRoom == null) {
            instantiated = Instantiate(nextRoom.gameObject, transform.position, transform.rotation).GetComponent<RoomData>();
            InstantiatedRooms.Add(instantiated);
            return instantiated;
        }
        instantiated = InstantiateRoomAt(nextRoom, nextRoom.mainEntrance, lastRoom.mainExit);
        AddExtraRooms(instantiated);
        foreach(Transform t in instantiated.waypoints)
        {
            gameManager.AddEnemyWaypoint(t);
        }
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
    private RoomData InstantiateRoomAt(RoomData roomData, Transform roomEntrance, Transform lastExit)
    {
        Quaternion beginq = lastExit.rotation;
        Vector3 begin = lastExit.position - beginq * roomEntrance.localPosition;
        return Instantiate(roomData.gameObject, begin, beginq).GetComponent<RoomData>();
    }

    private void AddExtraRooms(RoomData roomData) {
        if (roomData.extraRooms != null || roomData.extraRooms.Count > 0)
        {
            foreach (Transform t in roomData.extraRooms)
            {
                RoomData r;
                int i = Random.Range(0, 2);
                //Debug.Log("i = " + i);
                if (i == 1)
                {
                    int j = Random.Range(1, SideRooms.Count);
                    //Debug.Log("j = " + j);
                    r = InstantiateRoomAt(SideRooms[j], SideRooms[j].mainEntrance, t);
                }
                else
                {
                    r = InstantiateRoomAt(SideRooms[0], SideRooms[0].mainEntrance, t);
                }
                roomData.extraRoomObjects.Add(r);
            }
        }
    }
}
