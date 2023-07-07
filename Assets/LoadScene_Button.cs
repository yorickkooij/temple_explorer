using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene_Button : MonoBehaviour
{
    public string sceneName = "Room Loader Templates";
    public void Load() {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}
