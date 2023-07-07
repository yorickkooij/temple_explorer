using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomEnterTrigger : MonoBehaviour
{
    public Transform roomPosition;
    private RoomCamera gameCamera;

    private void Start() {
        gameCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<RoomCamera>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Player>() != null)
        {
            gameCamera.setNewCampos(roomPosition);
        }
    }
}
