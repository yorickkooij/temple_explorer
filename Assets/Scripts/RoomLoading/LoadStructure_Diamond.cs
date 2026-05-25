using System.Collections.Generic;
using UnityEngine;

public class LoadStructure_Diamond : MonoBehaviour {
    public int generations = 3;
    private GenerationRule roomselector =
        new GenerationRule() {
            ruleType = GenerationRuleType.ID,
            query = "room_basic",
            chance = 1
        };


    void Awake() {
        Quaternion quatzero = Quaternion.Euler(0, 0, 0);
        Vector3 v3zero = new Vector3(0, 0, 0);

        RoomInstantiator_New room1 = Instantiate(
            ObjectDictionary.Instance.getByRule(roomselector), v3zero, quatzero
            ).GetComponent<RoomInstantiator_New>();
        room1.GenerateObjects();

        var lastLayer = new List<RoomInstantiator_New> { room1 };
        var iterations = 0;
        while (lastLayer.Count > 0) {
            iterations++;
            var newLayer = new List<RoomInstantiator_New>();
            if (iterations <= generations) {
                RoomInstantiator_New firstNewRoom = NewRoom();
                ConnectRooms(lastLayer[0], firstNewRoom, 1, 3);
                newLayer.Add(firstNewRoom);
            }
            for (int i = 0; i < lastLayer.Count; i++) {
                if (i == lastLayer.Count - 1 && iterations > generations) {
                    continue;
                }
                RoomInstantiator_New newRoom = NewRoom();
                ConnectRooms(lastLayer[i], newRoom, 2, 0);
                newLayer.Add(newRoom);
            }
            newLayer.ForEach(room => room.GenerateObjects());
            ConnectAll(lastLayer, newLayer);
            lastLayer = newLayer;
        }
    }

    private RoomInstantiator_New NewRoom() {
        Quaternion quatzero = Quaternion.Euler(0, 0, 0);
        Vector3 v3zero = new Vector3(0, 0, 0);
        return Instantiate(
            ObjectDictionary.Instance.getByRule(roomselector), v3zero, quatzero
        ).GetComponent<RoomInstantiator_New>();
    }

    private void ConnectRooms(RoomInstantiator_New roomA, RoomInstantiator_New roomB, int connectionAIndex, int connectionBIndex) {
        Connection connectionA = roomA.connections[connectionAIndex];
        Connection connectionB = roomB.connections[connectionBIndex];
        Vector3 difference = connectionA.anchorPoint.transform.position - connectionB.anchorPoint.transform.position;
        Vector3 newPosition = roomB.gameObject.transform.position + difference;
        roomB.gameObject.transform.position = newPosition;
        Physics2D.SyncTransforms();
    }

    private void ConnectAll(List<RoomInstantiator_New> layerA, List<RoomInstantiator_New> layerB) {
        for (int i = 0; i < layerA.Count; i++) {
            layerA[i].FindMissingConnections(layerB);
        }
    }
}