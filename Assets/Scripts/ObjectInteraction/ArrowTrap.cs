using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTrap : MonoBehaviour
{
    public bool right = true;
    public float rechargeTime = 4;
    public float range = 7;
    public GameObject arrow;
    public float shotspeed = 30;
    private float rechargeIn = 0;
    private void Start() {
        GetComponent<SpriteRenderer>().flipX = !right;
        BoxCollider2D trigger = GetComponent<BoxCollider2D>();
        trigger.size = new Vector2(range, 0.5f);
        trigger.offset = new Vector2((right ? 1 : -1) * (0.5f + range/2), -0.15f); 
    }
    private void Update() {
        if(rechargeTime > 0) // Rechargetime 0 = no recharge
            rechargeIn -= Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision) {
        if (rechargeIn < 0 && collision.gameObject.GetComponent<Player>() != null) {
            rechargeIn = rechargeTime;
            var newArrow = GameObject.Instantiate(arrow, new Vector2(transform.position.x + (right ? 1.05f : -1.05f), transform.position.y), Quaternion.identity);
            newArrow.GetComponent<SpriteRenderer>().flipX = right;
            newArrow.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(shotspeed * (right ? 1 : -1), 0);
        }
    }
}
