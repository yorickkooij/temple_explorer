using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator ar;

    public float moveForce;
    public float jumpForce;

    [HideInInspector]
    public bool isOnSlope = false;
    private bool canWalkOnSlope;
    private float slopeDownAngle;
    private float slopeSideAngle;
    private float lastSlopeAngle;
    [SerializeField]
    private float maxSlopeAngle;
    private Vector2 slopeNormalPerp;

    [HideInInspector]
    public bool isSwinging = false;
    public Vector2 ropeHook;
    public float swingForce = 4f;

    [HideInInspector]
    public bool isGrounded = false;
    public Transform isGroundedChecker;
    public float checkGroundRadius =.2f;
    public float rememberGroundedFor;
    float lastTimeGrounded;
    public LayerMask groundLayer;

    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    private AudioSource audioSource, walkAudioSource;

    public GameObject fallEffect;

    [SerializeField]
    private PhysicsMaterial2D noFriction;
    [SerializeField]
    private PhysicsMaterial2D fullFriction;

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        ar = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        walkAudioSource = isGroundedChecker.GetComponent<AudioSource>();
        walkAudioSource.Pause();
    }

    // Update is called once per frame
    void Update() {
        CheckIfGrounded();
        Move();
        Jump();
    }

    void Move() {
        float x = Input.GetAxisRaw("Horizontal");
        float newvelocity = rb.velocity.x;
        if (isSwinging) {
            newvelocity *= .9975f; // friction with air
            if (x != 0) {
                var playerToHookDirection = (ropeHook - (Vector2)transform.position).normalized;

                Vector2 perpendicularDirection;
                if (x < 0) perpendicularDirection = new Vector2(-playerToHookDirection.y, playerToHookDirection.x);
                else perpendicularDirection = new Vector2(playerToHookDirection.y, -playerToHookDirection.x);

                var force = perpendicularDirection * swingForce;
                rb.AddForce(force, ForceMode2D.Force);

                if (isGrounded) moveWithSlopeCheck(x);
            }
        }
        else {
            if (x != 0) moveWithSlopeCheck(x);
            if ((isGrounded && x == 0) || Mathf.Sign(newvelocity)!=Mathf.Sign(x)) newvelocity *= .95f; // friction with ground
        }
            
        //rb.velocity = new Vector2(newvelocity, rb.velocity.y);
        bool standstill = (newvelocity > -1 && newvelocity < 1);
        if (!isGrounded || standstill) {
            walkAudioSource.Pause();
            ar.Play("Prospector1_Idle");
        }
        else {
            walkAudioSource.UnPause();
            ar.Play("Prospector1_walk");
        }
            
        if(x!=0) sr.flipX = x < 0;
    }
    private void moveWithSlopeCheck(float horizontalInput){
        Vector2 direction = (isOnSlope && canWalkOnSlope) ?
            new Vector2(slopeNormalPerp.x * -horizontalInput, slopeNormalPerp.y * -horizontalInput)
            : (horizontalInput > 0 ? Vector2.right : Vector2.left);
        Debug.Log(direction);
        rb.AddForce(moveForce * direction, ForceMode2D.Force);
    }
    void Jump() {
        if (!isSwinging && Input.GetKeyDown(KeyCode.W)
        && (isGrounded || Time.time - lastTimeGrounded <= rememberGroundedFor)) {
            audioSource.pitch = 0.75f + 0.5f* Random.value;
            audioSource.Play();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce/(1 + (rb.mass-1)/3));
        }
        BetterJump();
    }

    void BetterJump() {
        if (rb.velocity.y < 0) {
            rb.velocity += Vector2.up * Physics2D.gravity * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.W)) {
            rb.velocity += Vector2.up * Physics2D.gravity * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    void CheckIfGrounded() {
        Collider2D collider = Physics2D.OverlapCircle(isGroundedChecker.position, checkGroundRadius, groundLayer);
        if (collider != null) {
            if(!isGrounded && rb.velocity.y < -1f) Instantiate(fallEffect, isGroundedChecker.position, Quaternion.identity);
            isGrounded = true;
        }
        else {
            if(isGrounded) lastTimeGrounded = Time.time;
            isGrounded = false;
        }
        if(isGrounded) { SlopeCheck(); }
    }
    private void SlopeCheck() {
        SlopeCheckHorizontal(isGroundedChecker.position);
        SlopeCheckVertical(isGroundedChecker.position);
    }

    private void SlopeCheckHorizontal(Vector2 checkPos) {
        RaycastHit2D slopeHitFront = Physics2D.Raycast(checkPos, transform.right, checkGroundRadius, groundLayer);
        RaycastHit2D slopeHitBack = Physics2D.Raycast(checkPos, -transform.right, checkGroundRadius, groundLayer);
        if (slopeHitFront) {
            isOnSlope = true;
            slopeSideAngle = Vector2.Angle(slopeHitFront.normal, Vector2.up);
        } else if (slopeHitBack) {
            isOnSlope = true;
            slopeSideAngle = Vector2.Angle(slopeHitBack.normal, Vector2.up);
        } else {
            slopeSideAngle = 0.0f;
            isOnSlope = false;
        }
    }

    private void SlopeCheckVertical(Vector2 checkPos) {      
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, checkGroundRadius, groundLayer);
        if (hit) {
            slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;            
            slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up);
            if(slopeDownAngle != lastSlopeAngle) isOnSlope = true;                      
            lastSlopeAngle = slopeDownAngle;
        }
        if (slopeDownAngle > maxSlopeAngle || slopeSideAngle > maxSlopeAngle) canWalkOnSlope = false;
        else canWalkOnSlope = true;

        if (isOnSlope && canWalkOnSlope && Input.GetAxisRaw("Horizontal") == 0) rb.sharedMaterial = fullFriction;
        else rb.sharedMaterial = noFriction;
    }
}
