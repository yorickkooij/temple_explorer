using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RopeSystem : MonoBehaviour
{
    public GameObject ropeHingeAnchor;
    public DistanceJoint2D ropeJoint;
    public Player playerMovement;

    private bool ropeAttached;
    private Vector2 playerPosition;
    private Rigidbody2D ropeHingeAnchorRb;

    public LineRenderer ropeRenderer;
    public LayerMask ropeLayerMask;

    private float ropeMaxLength = 20f;
    private float ropeCurrentLength;
    private List<Vector2> ropePositions = new List<Vector2>();
    private bool distanceSet;

    public float climbSpeed = 3f;

    void Awake()
    {
        ropeJoint.enabled = false;
        playerPosition = transform.position;
        ropeHingeAnchorRb = ropeHingeAnchor.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        playerPosition = transform.position;

        if (ropeAttached)
        {
            if (ropePositions.Count > 0)
            {
                var lastRopePoint = ropePositions.Last();
                var Dir = (lastRopePoint - playerPosition).normalized;
                var playerToCurrentNextHit = Physics2D.Raycast(playerPosition, Dir, Vector2.Distance(playerPosition, lastRopePoint) - 0.1f, ropeLayerMask);

                if (playerToCurrentNextHit)
                {
                    var colliderWithVertices = playerToCurrentNextHit.collider as CompositeCollider2D;
                    if (colliderWithVertices != null)
                    {
                        var closestPointToHit = GetClosestColliderPointFromRaycastHit(playerToCurrentNextHit, colliderWithVertices);
                        ropePositions.Add(closestPointToHit);
                        distanceSet = false;
                    }
                }

                if (ropePositions.Count > 1)
                {
                    var secondLastRopepoint = ropePositions.ElementAt<Vector2>(ropePositions.Count - 2);
                    var playerToSecondLastHit = Physics2D.Raycast(playerPosition, (secondLastRopepoint - playerPosition).normalized, Vector2.Distance(playerPosition, secondLastRopepoint) - 0.1f, ropeLayerMask);
                    if (!playerToSecondLastHit.collider)
                    {
                        ropePositions.Remove(lastRopePoint);
                        distanceSet = false;
                    }

                }
            }
        }
        UpdateRopePositions();
        HandleRopeLength();
    }

    public void ConnectRope(Vector2 firstpoint, List<Vector2> rope)
    {
        ResetRope();
        ropeRenderer.enabled = true;
        ropeAttached = true;

        transform.GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, 2f), ForceMode2D.Impulse);
        playerMovement.isSwinging = true;

        ropePositions.Add(firstpoint);
        ropePositions.AddRange(rope);
        UpdateRopePositions();

        ropeJoint.distance = Vector2.Distance(playerPosition, ropePositions.Last());
        ropeJoint.enabled = true;
        ropeJoint.autoConfigureDistance = false;
        ropeJoint.maxDistanceOnly = true;

        playerMovement.ropeHook = ropePositions.Last();
    }
    public void HookMoved(Vector2 newposition)
    {
        ropePositions.Remove(ropePositions.First());
        ropePositions.Insert(0, newposition);
    }

    // 6
    public void ResetRope()
    {
        ropeJoint.enabled = false;
        ropeAttached = false;
        playerMovement.isSwinging = false;
        ropeRenderer.positionCount = 2;
        ropeRenderer.SetPosition(0, transform.position);
        ropeRenderer.SetPosition(1, transform.position);
        ropePositions.Clear();
    }

    private void HandleRopeLength()
    {
        // 1
        if (Input.GetAxis("Vertical") > 0f && ropeAttached)
        {
            ropeJoint.distance -= Time.deltaTime * climbSpeed / transform.GetComponent<Rigidbody2D>().mass;
            distanceSet = false;
        }
        else if (Input.GetAxis("Vertical") < 0f && ropeAttached && !playerMovement.isGrounded)
        {
            ropeJoint.distance += Time.deltaTime * climbSpeed * 1.5f;
            if (ropeJoint.distance + ropeCurrentLength > ropeMaxLength)
            {
                ropeJoint.distance = ropeMaxLength - ropeCurrentLength;
            }
            distanceSet = false;
        }
    }

    private void UpdateRopePositions()
    {
        ropeCurrentLength = 0f;
        // 1
        if (!ropeAttached)
        {
            return;
        }

        // 2
        ropeRenderer.positionCount = ropePositions.Count + 1;

        // 3
        for (var i = ropeRenderer.positionCount - 1; i >= 0; i--)
        {
            ropeCurrentLength += (i == ropeRenderer.positionCount - 1) ? 0 : Vector2.Distance(ropePositions.ElementAt(i), ropePositions.ElementAt(i + 1));
            if (i != ropeRenderer.positionCount - 1) // if not the Last point of line renderer
            {
                ropeRenderer.SetPosition(i, ropePositions[i]);

                // 4
                if (i == ropePositions.Count - 1 || ropePositions.Count == 1)
                {
                    var ropePosition = ropePositions[ropePositions.Count - 1];
                    if (ropePositions.Count == 1)
                    {
                        ropeHingeAnchorRb.transform.position = ropePosition;
                        if (!distanceSet)
                        {
                            ropeJoint.distance = Vector2.Distance(transform.position, ropePosition);
                            distanceSet = true;
                            playerMovement.ropeHook = ropePositions.Last();
                        }
                    }
                    else
                    {
                        ropeHingeAnchorRb.transform.position = ropePosition;
                        if (!distanceSet)
                        {
                            ropeJoint.distance = Vector2.Distance(transform.position, ropePosition);
                            distanceSet = true;
                            playerMovement.ropeHook = ropePositions.Last();
                        }
                    }
                }
                // 5
                else if (i - 1 == ropePositions.IndexOf(ropePositions.Last()))
                {
                    var ropePosition = ropePositions.Last();
                    ropeHingeAnchorRb.transform.position = ropePosition;
                    if (!distanceSet)
                    {
                        ropeJoint.distance = Vector2.Distance(transform.position, ropePosition);
                        distanceSet = true;
                        playerMovement.ropeHook = ropePositions.Last();
                    }
                }
            }
            else
            {
                // 6
                ropeRenderer.SetPosition(i, transform.position);
            }
        }
    }

    private Vector2 GetClosestColliderPointFromRaycastHit(RaycastHit2D hit, CompositeCollider2D polyCollider)
    {
        int pathCount = polyCollider.pathCount;

        var allPaths = new List<Vector2>();

        for (int i = 0; i < pathCount; i++)
        {
            Vector2[] pPoints = new Vector2[polyCollider.GetPathPointCount(i)];

            var path = polyCollider.GetPath(i, pPoints);
            allPaths.AddRange(pPoints);
        }
        Debug.Log(allPaths.Count);

        var result = Vector2.zero;
        var minDist = float.MaxValue;
        foreach (Vector2 path in allPaths)
        {
            var dist = Vector2.Distance(hit.point, polyCollider.transform.TransformPoint(path));
            if (dist < minDist)
            {
                minDist = dist;
                result = polyCollider.transform.TransformPoint(path);
            }
        }
        return result;
    }
}