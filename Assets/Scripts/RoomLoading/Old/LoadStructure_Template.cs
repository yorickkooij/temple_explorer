using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class LoadStructure_Template : MonoBehaviour
{
    public int maxlayers = 3;
    public float connectionChance = 0.6f;
    public GenerationRule[] rules;
    private ObjectDictionary dictionary;

    private Quaternion quatzero = Quaternion.Euler(0, 0, 0);
    private Vector3 v3zero = new Vector3(0,0,0);
    void Awake() {
        dictionary = GameObject.Find("ObjectDictionary").GetComponent<ObjectDictionary>();
        GeneratedObject newRoom = Instantiate(dictionary.getByRuleSet(rules), v3zero, quatzero);
        GenerateFromRoom(newRoom.GetComponent<RoomInstantiator>(), 1);
    }
    private void GenerateFromRoom(RoomInstantiator room, int layer) {
        if(layer >= maxlayers) return;
        if(Random.Range(0f, 1f) < connectionChance) { expandRoom(room, RoomConnection.rightTop, RoomConnection.leftBottom, layer); }
        if(Random.Range(0f, 1f) < connectionChance) { expandRoom(room, RoomConnection.rightBottom, RoomConnection.leftTop, layer); }
        if(Random.Range(0f, 1f) < connectionChance/2 && roomSpaceFree(room.getAnchorPoint(RoomConnection.rightBottom)))
            expandRoom(room, RoomConnection.rightTop, RoomConnection.leftTop, layer);
    }
    private void expandRoom(RoomInstantiator room, RoomConnection from, RoomConnection to, int currentLayer) {
        if(roomSpaceFree(room.getAnchorPoint(from))){
            GeneratedObject newRoom = Instantiate(dictionary.getByRuleSet(rules), v3zero, quatzero);
            RoomInstantiator newRoomI = newRoom.GetComponent<RoomInstantiator>();
            newRoomI.ConnectTo(room, from, to);
            GenerateFromRoom(newRoomI, currentLayer + 1);
        }
    }
    //Checks for existing anchor points to prevent rooms generating on top of each other
    private bool roomSpaceFree(CircleCollider2D anchor) {
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.SetLayerMask(Physics2D.GetLayerCollisionMask(anchor.gameObject.layer));
        filter.useLayerMask = true;

        List<Collider2D> results = new List<Collider2D>();
        int collisions = Physics2D.OverlapCollider(anchor, filter, results);
        return collisions == 0;
    }
}
