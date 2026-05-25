using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadStructure : MonoBehaviour
{
    // Start is called before the first frame update
    public int layers = 3;
    public GameObject entrance, lowToTwo, highToTwo, twoToTwo, lowToLow, highToHigh;
    void Awake() {
        // Some Constants
        Quaternion rot = Quaternion.Euler(0, 0, 0);
        Vector2 roomSize = new Vector3(17, 13);
        //Room initialization
        Instantiate(entrance, new Vector3(0,0,0), rot);
        for(int depth = 1; depth <= layers; depth++){
            Instantiate(depth==layers?lowToLow:lowToTwo, new Vector3(depth * roomSize.x, (depth*0.5f)*roomSize.y, 0), rot);
            Instantiate(depth==layers?highToHigh:highToTwo, new Vector3(depth * roomSize.x, -(depth*0.5f)*roomSize.y, 0), rot);
            for(int middleRooms = 1; middleRooms <= depth; middleRooms++)
                Instantiate(twoToTwo, new Vector3(depth * roomSize.x, (depth*0.5f - middleRooms)*roomSize.y, 0), rot);
        }
        for(int depth = 1; depth < layers; depth++){
            var xpos = layers * roomSize.x + depth * roomSize.x;

            GameObject a = Instantiate(lowToTwo, new Vector3(xpos, ((layers - depth)*0.5f)*roomSize.y, 0), rot);
            a.transform.localScale += new Vector3(-2.0f, 0f, 0f);
            GameObject b = Instantiate(highToTwo, new Vector3(xpos, -((layers - depth)*0.5f)*roomSize.y, 0), rot);
            b.transform.localScale += new Vector3(-2.0f, 0f, 0f);
            for(int middleRooms = 1; middleRooms < (layers - depth); middleRooms++)
                Instantiate(twoToTwo, new Vector3(xpos, ((layers - depth)*0.5f - middleRooms)*roomSize.y, 0), rot);
        }
        GameObject exit = Instantiate(entrance, new Vector3((2*layers)*roomSize.x,0,0), rot);
        exit.transform.localScale += new Vector3(-2.0f, 0f, 0f);
    }
}
