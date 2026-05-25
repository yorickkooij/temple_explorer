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

    private bool isOnSlope = false;
    private bool canWalkOnSlope = false;
    private float slopeDownAngle;
    private float slopeSideAngle;

    [SerializeField] private readonly float maxSlopeAngle;
    private Vector2 slopeNormalPerp;

    [HideInInspector] public bool isSwinging = false;
    public Vector2 ropeHook;
    public float swingForce = 4f;

    [HideInInspector]
    public bool isGrounded = false;
    public Transform isGroundedChecker;
    public float checkGroundRadius = .2f;
    public float rememberGroundedFor;
    float lastTimeGrounded;
    public LayerMask groundLayer;

    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    private AudioSource audioSource, walkAudioSource;

    public GameObject fallEffect;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        sr = GetComponent<SpriteRenderer>();
        ar = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        walkAudioSource = isGroundedChecker.GetComponent<AudioSource>();
        walkAudioSource.Pause();
    }

    // Update is called once per frame
    void Update()
    {
        CheckIfGrounded();
        Move();
        Jump();
        ApplyGravity();
    }
    void CheckIfGrounded()
    {
        RaycastHit2D collider = Physics2D.Raycast(isGroundedChecker.position, Vector2.down, checkGroundRadius, groundLayer);
        if (collider)
        {
            if (!isGrounded && rb.linearVelocity.y < -1f) Instantiate(fallEffect, isGroundedChecker.position, Quaternion.identity);
            isGrounded = true;
            SlopeCheck();
        }
        else
        {
            if (isGrounded) lastTimeGrounded = Time.time;
            isGrounded = false;
        }
    }
    private void SlopeCheck()
    {
        SlopeCheckHorizontal(isGroundedChecker.position);
    }
    private void SlopeCheckHorizontal(Vector2 checkPos)
    {
        RaycastHit2D slopeHitFront = Physics2D.Raycast(checkPos, transform.right, checkGroundRadius, groundLayer);
        RaycastHit2D slopeHitBack = Physics2D.Raycast(checkPos, -transform.right, checkGroundRadius, groundLayer);
        if (slopeHitFront)
        {
            isOnSlope = true;
            slopeSideAngle = Vector2.Angle(slopeHitFront.normal, Vector2.up);
            SlopeCheckVertical(checkPos);
        }
        else if (slopeHitBack)
        {
            isOnSlope = true;
            slopeSideAngle = Vector2.Angle(slopeHitBack.normal, Vector2.up);
            SlopeCheckVertical(checkPos);
        }
        else
        {
            slopeSideAngle = 0.0f;
            isOnSlope = false;
        }
    }
    private void SlopeCheckVertical(Vector2 checkPos)
    {
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, checkGroundRadius * 2, groundLayer);
        if (hit)
        {
            slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;
            slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up); ;
        }
        canWalkOnSlope = (slopeDownAngle <= maxSlopeAngle || slopeSideAngle <= maxSlopeAngle);
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float newvelocity = rb.linearVelocity.x;
        if (isSwinging)
        {
            newvelocity *= .9975f; // friction with air
            if (x != 0)
            {
                Vector2 playerToHookDirection = (ropeHook - (Vector2)transform.position).normalized;

                Vector2 perpendicularDirection;
                if (x < 0) perpendicularDirection = new Vector2(-playerToHookDirection.y, playerToHookDirection.x);
                else perpendicularDirection = new Vector2(playerToHookDirection.y, -playerToHookDirection.x);

                Vector2 force = perpendicularDirection * swingForce;
                rb.AddForce(force, ForceMode2D.Force);

                if (isGrounded) moveWithSlopeCheck(x);
            }
        }
        else
        {
            if (x != 0) moveWithSlopeCheck(x);
            // Debug.Log("x: " + x + ", velocity: " + newvelocity);
            if (isGrounded && !(isOnSlope && !canWalkOnSlope) // apply friction when standing on ground or walkable slope
                && (x == 0 || Mathf.Sign(newvelocity) != Mathf.Sign(x)))
            { // only when directional input is 0 or in opposite direction of movement
              // Debug.Log("applying friction!");
                newvelocity *= .95f; // friction
            }
        }

        rb.linearVelocity = new Vector2(newvelocity, rb.linearVelocity.y);
        bool standstill = (newvelocity > -1 && newvelocity < 1);
        if (!isGrounded || standstill)
        {
            walkAudioSource.Pause();
            ar.Play("Prospector1_Idle");
        }
        else
        {
            walkAudioSource.UnPause();
            ar.Play("Prospector1_walk");
        }

        if (x != 0) sr.flipX = x < 0;
    }
    private void moveWithSlopeCheck(float horizontalInput)
    {
        Vector2 direction = (isOnSlope && canWalkOnSlope) ?
            new Vector2(slopeNormalPerp.x * -horizontalInput, slopeNormalPerp.y * -horizontalInput)
            : (horizontalInput > 0 ? Vector2.right : Vector2.left);
        Debug.DrawRay(this.isGroundedChecker.position, direction, Color.blue);
        rb.AddForce(moveForce * direction, ForceMode2D.Force);
    }

    void Jump()
    {
        if (!isSwinging && Input.GetKeyDown(KeyCode.W)
        && (isGrounded || Time.time - lastTimeGrounded <= rememberGroundedFor))
        {
            audioSource.pitch = 0.75f + 0.5f * Random.value;
            audioSource.Play();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce / (1 + (rb.mass - 1) / 3));
            lastTimeGrounded = int.MinValue;
            isGrounded = false;
        }
    }
    void BetterJump()
    {
        if (isGrounded || isOnSlope) return;
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(KeyCode.W))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    private void ApplyGravity()
    {
        //Debug.Log("grounded: " + isGrounded);
        //Debug.Log("isOnSlope: " + isOnSlope);
        //Debug.Log("canWalkOnSlope: " + canWalkOnSlope);
        if (isGrounded == false || (isOnSlope && !canWalkOnSlope))
        {
            //normal gravity, active when not grounded.
            rb.AddForce(Physics.gravity * rb.mass, ForceMode2D.Force);
            Debug.DrawRay(this.isGroundedChecker.position, Physics.gravity * rb.mass, Color.red);
        }
        else
        {
            Vector2 gravityDirection = Vector2.Perpendicular(slopeNormalPerp).normalized;
            rb.AddForce(gravityDirection * Physics.gravity.magnitude * rb.mass, ForceMode2D.Force);
            Debug.DrawRay(this.isGroundedChecker.position, gravityDirection * Physics.gravity.magnitude * rb.mass, Color.green);
        }
    }
}
