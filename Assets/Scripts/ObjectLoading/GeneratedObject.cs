using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneratedObject : MonoBehaviour
{
    public string id;
    public string[] tags = {};
    public float rarity = 10;
    public Transform anchorPoint;

    public void Reposition(Transform otherAnchorPoint){
        Reposition(otherAnchorPoint.position);
    }
    public void Reposition(Vector3 otherAnchorPoint){
        Vector3 difference = anchorPoint.position - otherAnchorPoint;
        if(difference!=Vector3.zero){
            gameObject.transform.position = gameObject.transform.position - difference;;
            Physics2D.SyncTransforms();
        }
    }
    private void Start() {
        anchorPoint.gameObject.SetActive(false);  
    }
}
