using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeGenerator : MonoBehaviour
{
    public GameObject from, to;
    public GameObject bridgeParts;
    public LineRenderer ropeRenderer;
    public float interval = 0.8f;
    public float generationchance = 0.6f;
    private readonly List<GameObject> positions = new List<GameObject>();
    void Start()
    {
        if (Random.Range(0f, 1f) > generationchance) {
            Destroy(from);
            Destroy(to);
            return;
        };
        var distance = (int)((to.transform.position - from.transform.position).magnitude / interval);
        Vector3 distance_parts = (to.transform.position - from.transform.position) / distance;
        GameObject lastObject = from;
        positions.Add(from);
        for(int i = 1; i < distance; i++) {
            var newPart = GameObject.Instantiate(bridgeParts, from.transform.position + i * distance_parts, Quaternion.identity);
            Connect2(lastObject, newPart, distance_parts.magnitude);
            positions.Add(newPart);
            lastObject = newPart;
        }
        Connect2(to, lastObject, distance_parts.magnitude);
        positions.Add(to);
        ropeRenderer.positionCount = positions.Count;
    }
    private void Connect2(GameObject from, GameObject to, float distance) {
        HingeJoint2D joint = from.AddComponent<HingeJoint2D>();
        joint.connectedBody = to.GetComponent<Rigidbody2D>();
        joint.autoConfigureConnectedAnchor = true;
        //joint.autoConfigureDistance = true;
        //joint.maxDistanceOnly = true;
        // joint.dampingRatio = 1f;
        // joint.frequency = 0;
        joint.enableCollision = false;
    
    }
    void Update() {
        Vector3[] newPositions = new Vector3[positions.Count];
        int index = 0;
        positions.ForEach( obj => { newPositions[index] = obj.transform.position; index++; });
        ropeRenderer.SetPositions(newPositions);
    }
}
