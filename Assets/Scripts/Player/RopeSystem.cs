using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum RopeState {
    Idle, Fired, Hooked, ReelIn
}

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(Player))]
[RequireComponent(typeof(DistanceJoint2D))]
public class RopeSystem : MonoBehaviour {
    public GameObject ropeHingeAnchor;
    [HideInInspector] public RopeState ropeState = RopeState.Idle;
    [HideInInspector] public List<Vector2> ropePositions = new List<Vector2>();
    private Rigidbody2D ropeHingeAnchorRb;
    private LineRenderer ropeRenderer;
    private LayerMask ropeLayerMask;
    private DistanceJoint2D ropeJoint;
    private Player player;
    private float ropeCurrentLength;
    private bool distanceSet;
    private Vector2 playerPosition => transform.position;

    // Settings
    public float climbSpeed = 3f;
    public float ropeMaxLength = 20f;

    void Awake() {
        ropeJoint = GetComponent<DistanceJoint2D>();
        ropeJoint.enabled = false;
        ropeHingeAnchorRb = ropeHingeAnchor.GetComponent<Rigidbody2D>();
        ropeRenderer = GetComponent<LineRenderer>();
        ropeLayerMask = LayerMask.GetMask("Ground");
        player = GetComponent<Player>();
    }

    void Update() {
        if (ropeState == RopeState.Hooked) {
            RopeCollisionCheck();
        }
        if (ropeState != RopeState.Idle) {
            UpdateRopePositions();
        }
        if (ropeState == RopeState.Hooked) {
            HandleRopeLength();
        }
    }

    public void ResetRope() {
        ropeJoint.enabled = false;
        ropeState = RopeState.Idle;
        ropeRenderer.positionCount = 2;
        ropeRenderer.SetPosition(0, transform.position);
        ropeRenderer.SetPosition(1, transform.position);
        ropePositions.Clear();
    }

    void RopeCollisionCheck() {
        if (ropePositions.Count == 0) { return; }
        Vector2 ropePoint = ropePositions.Last();
        Vector2 Dir = (ropePoint - playerPosition).normalized;
        RaycastHit2D ropeHit = Physics2D.Raycast(
            playerPosition, Dir, Vector2.Distance(playerPosition, ropePoint) - 0.1f, ropeLayerMask
        );

        if (ropeHit) {
            CompositeCollider2D colliderWithVertices = ropeHit.collider as CompositeCollider2D;
            if (colliderWithVertices != null) {
                Vector2 closestPointToHit = RopeMath.GetClosestColliderPointFromRaycastHit(ropeHit, colliderWithVertices);
                ropePositions.Add(closestPointToHit);
                distanceSet = false;
            }
        }

        if (ropePositions.Count > 1) {
            ropePoint = ropePositions[ropePositions.Count - 2];
            Dir = (ropePoint - playerPosition).normalized;
            // Check to see if rope should "come loose" from the last rope point
            ropeHit = Physics2D.Raycast(
                playerPosition, Dir, Vector2.Distance(playerPosition, ropePoint) - 0.1f, ropeLayerMask
            );
            if (!ropeHit.collider) {
                ropePositions.Remove(ropePositions.Last());
                distanceSet = false;
            }
        }
    }

    private void UpdateRopePositions() {
        ropeCurrentLength = 0f;
        var ropeCount = ropePositions.Count;
        if (ropeState != RopeState.Hooked || ropeCount == 0) { return; }

        ropeRenderer.positionCount = ropeCount + 1;
        ropeRenderer.SetPosition(0, ropePositions[0]);

        for (var segment = 0; segment < ropeCount - 1; segment++) {
            ropeCurrentLength += Vector2.Distance(ropePositions[segment], ropePositions[segment + 1]);
            ropeRenderer.SetPosition(segment + 1, ropePositions[segment + 1]);
        }

        Vector2 lastRopePoint = ropePositions[ropeCount - 1];
        ropeHingeAnchorRb.transform.position = lastRopePoint;
        if (!distanceSet) {
            ropeJoint.distance = Vector2.Distance(transform.position, lastRopePoint);
            distanceSet = true;
        }

        ropeRenderer.SetPosition(ropeCount, transform.position);
    }

    private void HandleRopeLength() {
        if (Input.GetAxis("Vertical") > 0f) {
            ropeJoint.distance -= Time.deltaTime * climbSpeed / transform.GetComponent<Rigidbody2D>().mass;
            distanceSet = false;
        }
        else if (Input.GetAxis("Vertical") < 0f && !player.isGrounded) {
            ropeJoint.distance += Time.deltaTime * climbSpeed * 1.5f;
            if (ropeJoint.distance + ropeCurrentLength > ropeMaxLength) {
                ropeJoint.distance = ropeMaxLength - ropeCurrentLength;
            }
            distanceSet = false;
        }
    }

    public void ConnectRope(Vector2 firstpoint, List<Vector2> rope) {
        ResetRope();
        ropeRenderer.enabled = true;
        ropeState = RopeState.Hooked;

        transform.GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, 2f), ForceMode2D.Impulse);

        ropePositions.Add(firstpoint);
        ropePositions.AddRange(rope);
        UpdateRopePositions();

        ropeJoint.distance = Vector2.Distance(playerPosition, ropePositions.Last());
        ropeJoint.enabled = true;
        ropeJoint.autoConfigureDistance = false;
        ropeJoint.maxDistanceOnly = true;

    }
    public void HookMoved(Vector2 newposition) {
        if(ropePositions.Count == 0) { return; }
        ropePositions.Remove(ropePositions.First());
        ropePositions.Insert(0, newposition);
    }
}