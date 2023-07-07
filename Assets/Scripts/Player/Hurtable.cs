using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hurtable : MonoBehaviour
{
    public float hurtTime = 0.5f;
    public float coolDowntime = 2f;
    public float hurtForce = 3f;
    public Sprite hurtSprite;

    private Sprite regularSprite;
    private SpriteRenderer sr;
    private Player movement;
    private Rigidbody2D rb;
    private Animator am;
    private Collider2D cd;
    private RopeSystem rs;

    private float lasthurt = -999f;
    public int lives = 3;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<Player>();
        rb = GetComponent<Rigidbody2D>();
        am = GetComponent<Animator>();
        cd = GetComponent<Collider2D>();
        rs = GetComponent<RopeSystem>();
        regularSprite = sr.sprite;
    }

    public void Hurt(GameObject hurter)
    {
        if (Time.time > lasthurt + coolDowntime)
        {
            lasthurt = Time.time;
            lives -= 1;

            if (lives <= 0) Die();
                sr.sprite = hurtSprite;

                if (movement != null) movement.enabled = false;
                if (am != null) am.enabled = false;

                Vector2 dir = (transform.position - hurter.transform.position).normalized;
                rb.AddForce(dir * 3f, ForceMode2D.Impulse);
                sr.flipX = dir.x > 0;

                if(lives > 0)StartCoroutine(StopHurtAfterTime());
        }
    }
    public void AddLife(int lives)
    {
        this.lives += lives;
    }
    IEnumerator StopHurtAfterTime()
    {
        yield return new WaitForSeconds(hurtTime);
        sr.sprite = regularSprite;
        if (movement != null) movement.enabled = true;
        if (am != null) am.enabled = true;
    }
    private void Die()
    {
        cd.enabled = false;
        rb.AddForce(Vector2.up * 2f, ForceMode2D.Impulse);
        if (rs != null) { rs.ResetRope(); rs.enabled = false; }
    }
}
