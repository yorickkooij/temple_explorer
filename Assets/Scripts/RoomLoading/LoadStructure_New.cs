using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LoadStructure_New : MonoBehaviour
{
    public int rooms = 10;
    public GenerationRule[] rules;
    private ObjectDictionary dictionary;
    private Quaternion quatzero = Quaternion.Euler(0, 0, 0);
    private Vector3 v3zero = new Vector3(0,0,0);
    private readonly List<RoomInstantiator_New> allRooms = new List<RoomInstantiator_New>();
    void Awake() {
        dictionary = ObjectDictionary.Instance;
        RoomInstantiator_New newRoom = Instantiate(dictionary.getByRuleSet(rules), v3zero, quatzero).GetComponent<RoomInstantiator_New>();
        allRooms.Add(newRoom);
        for(int i = 1; i < rooms; i ++) {
            if(!Generate()) {
                Debug.Log("Could not generate all rooms");
                return;
            }
        }
        foreach(RoomInstantiator_New room in allRooms) {
            room.GenerateObjects();
        }
    }
    private bool Generate() {
        IOrderedEnumerable<RoomInstantiator_New> randomList = allRooms.FindAll(room => room.GetConnections(Direction.Undefined, true).Count > 0).OrderBy(x => Random.value + x.getGepth + x.penalty);
        RoomInstantiator_New newRoom = Instantiate(dictionary.getByRuleSet(rules), v3zero, quatzero).GetComponent<RoomInstantiator_New>();
        foreach(RoomInstantiator_New other in randomList) {
            if(newRoom.ConnectTo(other, allRooms)) {
                allRooms.Add(newRoom);
                return true;
            }
        }
        return false;
    }
}
