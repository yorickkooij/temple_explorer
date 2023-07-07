using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Behaviour_Bat : MonoBehaviour
{
    public float followdistance = 4f, speed = 2f, idlespeed = 1f, directionChangeInterval = 1;
    Player player;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 movedir;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindObjectOfType<Player>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }
    private void Awake()
    {
        NewDirection();
        StartCoroutine(NewHeading());
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 relativepos =  player.transform.position - transform.position;
        float dist = relativepos.magnitude;
        
        if (dist < followdistance)
        {
            Vector2 dir = relativepos.normalized;
            float step = speed * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, step);
            rb.MovePosition(transform.position);
            sr.flipX = dir.x < 0;
            movedir = dir;
        }
        else
        {
            float step = idlespeed * Time.deltaTime;
            transform.position += (Vector3) (step * movedir);
            sr.flipX = movedir.x < 0;
        }
        
    }

    IEnumerator NewHeading()
    {
        while (true)
        {
            float anglechange = Mathf.PI * (Random.value - 0.5f);
            float _x = movedir.x * Mathf.Cos(anglechange) - movedir.y * Mathf.Sin(anglechange);
            float _y = movedir.x * Mathf.Sin(anglechange) + movedir.y * Mathf.Cos(anglechange);
            movedir = new Vector2(_x, _y);
            yield return new WaitForSeconds(directionChangeInterval);
        }
    }

    void NewDirection()
    {
        var angle = Random.value * Mathf.PI * 2;
        movedir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        NewDirection();
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        NewDirection();
    }

}
