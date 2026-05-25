using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Behaviour_Walking : MonoBehaviour {
    public float followdistance = 4f, speed = 2f, idlespeed = 1f, standstillchance = .3f;
    public float minDirectionChangeInterval = 1, maxDirectionChangeInterval = 1.5f;
    Player player;
    Rigidbody2D rb;
    SpriteRenderer sr;
    public Transform isGroundedLeft, isGroundedRight;
    public LayerMask groundLayer;
    Animator ar;
    Vector2 targetVelocity;

    readonly bool animationRightDirection = true;
    void Start() {
        player = FindAnyObjectByType<Player>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        ar = GetComponent<Animator>();
        NewDirection();
        StartCoroutine(NewHeading());
    }

    // Update is called once per frame
    void Update() {
        bool inPlayerRange = TryFollow();
        float velocitydiff = targetVelocity.x - rb.linearVelocity.x;
        if (velocitydiff != 0) {
            bool groundedLeft = CheckIfGrounded(isGroundedLeft);
            bool groundedRight = CheckIfGrounded(isGroundedRight);
            if (groundedLeft || groundedRight || inPlayerRange) {
                //Check if edge was reached
                if (!inPlayerRange && ((targetVelocity.x > 0 && !groundedRight) || (targetVelocity.x < 0 && !groundedLeft))) {
                    if (Random.Range(0f, 1f) < standstillchance) {
                        targetVelocity.x = 0;
                        ar.Play("Idle");
                    }
                    else {
                        targetVelocity.x = -targetVelocity.x;
                        velocitydiff = targetVelocity.x - rb.linearVelocity.x;
                    }
                }
                // adapt the velocity (only when grounded)
                rb.linearVelocity += new Vector2(velocitydiff * 0.05f, 0);
            }
            if (!groundedLeft && !groundedRight)
                rb.linearVelocity *= new Vector2(0.95f, 1f);
        }
        if (Mathf.Abs(rb.linearVelocity.x) > 0.2f * Mathf.Abs(targetVelocity.x) && targetVelocity.x != 0)
            sr.flipX = rb.linearVelocity.x > 0 ? animationRightDirection : !animationRightDirection;
    }

    private bool TryFollow() {
        Vector2 relativepos = player.transform.position - transform.position;
        float dist = relativepos.magnitude;
        if (dist < followdistance) {

            float xdist = Mathf.Abs(relativepos.x);
            if (xdist < 0.1f * speed) {
                targetVelocity.x = 0;
                ar.Play("Idle");
            }
            else if (relativepos.x > 0) {
                targetVelocity.x = speed;
                ar.Play("Walking");
            }
            else {
                targetVelocity.x = -speed;
                ar.Play("Walking");
            }
            return true;
        }
        return false;
    }
    IEnumerator NewHeading() {
        while (true) {
            NewDirection();
            yield return new WaitForSeconds(minDirectionChangeInterval == maxDirectionChangeInterval ?
                minDirectionChangeInterval : Random.Range(minDirectionChangeInterval, maxDirectionChangeInterval));
        }
    }

    void NewDirection() {
        if (Random.Range(0f, 1f) < standstillchance) {
            targetVelocity.x = 0;
            ar.Play("Idle");
        }
        else {
            targetVelocity.x = Random.Range(0f, 1f) > 0.5f ? idlespeed : -idlespeed;
            ar.Play("Walking");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (targetVelocity == Vector2.zero) {
            NewDirection();
        }
        else {
            targetVelocity = targetVelocity * -1;
        }
    }

    private bool CheckIfGrounded(Transform isGroundedChecker) {
        Collider2D collider = Physics2D.OverlapCircle(isGroundedChecker.position, .05f, groundLayer);
        return collider != null;
    }
}
