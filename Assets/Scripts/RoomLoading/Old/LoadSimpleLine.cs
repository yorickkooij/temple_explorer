using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSimpleLine : MonoBehaviour
{
    public int roomsOnEachSide = 3;
    public GameObject roomPrefab;
    // Start is called before the first frame update
    void Start() {
        for(int i = -roomsOnEachSide; i <= roomsOnEachSide; i++){
            Quaternion rot = Quaternion.Euler(0, 0, 0);
            GameObject instance = Instantiate(roomPrefab, new Vector3(i * 17, 0, 0), rot);
        }
    }
}
