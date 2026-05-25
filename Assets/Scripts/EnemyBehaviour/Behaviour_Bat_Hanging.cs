using UnityEngine;

public class Behaviour_Bat_Hanging : MonoBehaviour
{
    public Behaviour_Bat batObject;
    Player Player;
    public float wakeDistance = 3f;
    
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        Player = FindAnyObjectByType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector2.Distance(transform.position,Player.transform.position)<wakeDistance)
        {
            WakeUp();
        }
    }

    private void WakeUp()
    {
        batObject.gameObject.SetActive(true);
        sr.enabled = false;
        bc.enabled = false;
    }
}
