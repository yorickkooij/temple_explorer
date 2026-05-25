using UnityEngine;

public class RoomEnterTrigger : MonoBehaviour {
    public Transform roomPosition;
    private RoomCamera gameCamera;

    private void Start() {
        gameCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<RoomCamera>();
        
        Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.GetComponent<Player>() != null) {
            gameCamera.setNewCampos(roomPosition);
        }
    }
}
