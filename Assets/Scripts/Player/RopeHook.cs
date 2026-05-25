using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(AudioSource))]
public class RopeHook : MonoBehaviour {
    
    private LayerMask ropeLayerMask;
    
    private GameObject owner;
    private RopeSystem ropeSystem;
    private SpriteRenderer sprite;
    private Collider2D mCollider;
    private Rigidbody2D rb;
    private readonly List<Vector2> ropePositions = new();
    private LineRenderer ropeRenderer;
    private AudioSource audioSource;
    private Vector2 hookpos, oldHookPos, playerpos;

    // Settings
    public float firingForce = 30f;
    public AudioClip shootAudio, hitAudio;

    void Awake() {
        sprite = GetComponent<SpriteRenderer>();
        mCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        ropeRenderer = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();
        owner = GetComponentInParent<Player>().gameObject;
        ropeSystem = owner.GetComponent<RopeSystem>();
        Physics2D.IgnoreCollision(owner.GetComponent<Collider2D>(), mCollider);
        ropeLayerMask = LayerMask.GetMask("Ground");
    }

    void Update() {
        hookpos = transform.position;
        playerpos = owner.transform.position;
        var idle = ropeSystem.ropeState == RopeState.Idle;
        var fired = ropeSystem.ropeState == RopeState.Fired;
        var hooked = ropeSystem.ropeState == RopeState.Hooked;

        if (fired) {
            RopeCollisionCheck();
            UpdateRopePositions();
        }
        if (idle && Input.GetMouseButton(0)) {
            FireHook();
        }
        if ((fired || hooked) && Input.GetMouseButton(1)) {
            ResetHook();
        }
        if (hooked && oldHookPos != (Vector2)transform.position) {
            ropeSystem.HookMoved(transform.position);
            oldHookPos = transform.position;
        }
    }

    public void FireHook() {
        audioSource.PlayOneShot(shootAudio);
        Vector3 worldMousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f));
        Vector3 facingDirection = worldMousePosition - owner.transform.position;
        var aimAngle = Mathf.Atan2(facingDirection.y, facingDirection.x);
        if (aimAngle < 0f) aimAngle = Mathf.PI * 2 + aimAngle;

        Vector3 aimDirection = (Quaternion.Euler(0, 0, aimAngle * Mathf.Rad2Deg) * Vector2.right).normalized;

        mCollider.enabled = true;
        sprite.enabled = true;
        ropeRenderer.enabled = true;
        transform.position = owner.transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.SetRotation((aimAngle + 0.5f * Mathf.PI) * Mathf.Rad2Deg);
        rb.AddForce(aimDirection * firingForce, ForceMode2D.Impulse);
        ropeSystem.ropeState = RopeState.Fired;
        UpdateRopePositions();
    }

    public void ResetHook() {
        mCollider.enabled = false;
        sprite.enabled = false;
        ropeRenderer.enabled = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        transform.position = owner.transform.position;
        transform.SetParent(owner.transform);
        ropePositions.Clear();
        rb.linearVelocity = Vector2.zero;
        ropeSystem.ResetRope();
    }

    private void RopeCollisionCheck() {
        Vector2 lastRopePoint = ropePositions.Any<Vector2>() ? ropePositions.First() : playerpos;
        Vector2 Dir = (lastRopePoint - hookpos).normalized;
        var rotAngle = Mathf.Atan2(Dir.y, Dir.x);
        rb.SetRotation((rotAngle - 0.5f * Mathf.PI) * Mathf.Rad2Deg);
        Debug.DrawLine(hookpos, hookpos + Dir, Color.green, 1f);
        RaycastHit2D hookToCurrentNextHit = Physics2D.Raycast(hookpos, Dir, Mathf.Max(0, Vector2.Distance(hookpos, lastRopePoint) - 0.1f), ropeLayerMask);
        
        if (hookToCurrentNextHit) {
            CompositeCollider2D colliderWithVertices = hookToCurrentNextHit.collider as CompositeCollider2D;
            if (colliderWithVertices != null) {
                Vector2 closestPointToHit = RopeMath.GetClosestColliderPointFromRaycastHit(hookToCurrentNextHit, colliderWithVertices);
                ropePositions.Insert(0, closestPointToHit);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision) {
        audioSource.PlayOneShot(hitAudio);
        transform.SetParent(collision.transform);
        mCollider.enabled = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
        ropeRenderer.enabled = false;
        oldHookPos = transform.position;
        ropeSystem.ConnectRope(transform.position, ropePositions);
    }

    private void UpdateRopePositions() {
        ropeRenderer.positionCount = 2 + ropePositions.Count;
        ropeRenderer.SetPosition(0, transform.position);
        for (var i = 0; i < ropePositions.Count; i++)
            ropeRenderer.SetPosition(i + 1, ropePositions[i]);
        ropeRenderer.SetPosition(ropePositions.Count + 1, owner.transform.position);
    }
}
