using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RopeHook : MonoBehaviour
{
    public float firingForce = 30f;
    public GameObject player;
    public LayerMask ropeLayerMask;
    public RopeSystem ropeSystem;

    private SpriteRenderer sprite;
    private Collider2D mCollider;
    private Rigidbody2D rb;
    private List<Vector2> ropePositions = new List<Vector2>();
    private LineRenderer ropeRenderer;
    private bool fired = false, hooked = false, reeling = false;
    private Vector2 oldHookPos;
    private AudioSource audioSource;
    public AudioClip shootAudio, hitAudio;

    private Vector2 hookpos, playerpos;
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        mCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        ropeRenderer = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();
        Physics2D.IgnoreCollision(player.GetComponent<Collider2D>(), mCollider);
    }

    // Update is called once per frame
    void Update()
    {
        hookpos = transform.position;
        playerpos = player.transform.position;

        
        if(fired&&!hooked)
        {
            Vector2 lastRopePoint = ropePositions.Any<Vector2>()?ropePositions.First():playerpos;
            var Dir = (lastRopePoint - hookpos).normalized;
            var rotAngle = Mathf.Atan2(Dir.y, Dir.x);
            rb.SetRotation((rotAngle - 0.5f * Mathf.PI) * Mathf.Rad2Deg);
            Debug.DrawLine(hookpos, hookpos + Dir, Color.green, 1f);
            var hookToCurrentNextHit = Physics2D.Raycast(hookpos, Dir, Mathf.Max(0,Vector2.Distance(hookpos, lastRopePoint) - 0.1f), ropeLayerMask);

            // 3
            if (hookToCurrentNextHit)
            {
                var colliderWithVertices = hookToCurrentNextHit.collider as CompositeCollider2D;
                if (colliderWithVertices != null)
                {
                    var closestPointToHit = GetClosestColliderPointFromRaycastHit(hookToCurrentNextHit, colliderWithVertices);
                    ropePositions.Insert(0,closestPointToHit);
                }
            }
            
            UpdateRopePositions();
        }

        if (!fired && Input.GetMouseButton(0))
        {
            audioSource.PlayOneShot(shootAudio);
            var worldMousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f));
            var facingDirection = worldMousePosition - player.transform.position;
            var aimAngle = Mathf.Atan2(facingDirection.y, facingDirection.x);
            if (aimAngle < 0f) aimAngle = Mathf.PI * 2 + aimAngle;

            var aimDirection = (Quaternion.Euler(0, 0, aimAngle * Mathf.Rad2Deg) * Vector2.right).normalized;

            mCollider.enabled = true;
            sprite.enabled = true;
            ropeRenderer.enabled = true;
            transform.position = player.transform.position;
            rb.linearVelocity = Vector2.zero;
            rb.SetRotation((aimAngle + 0.5f * Mathf.PI) * Mathf.Rad2Deg);
            rb.AddForce(aimDirection * firingForce, ForceMode2D.Impulse);
            fired = true;
            UpdateRopePositions();
        }

        if (fired && Input.GetMouseButton(1))
        {
            ResetHook();
        }
        if(fired && hooked)
        {
            if (oldHookPos != (Vector2)transform.position)
            {
                ropeSystem.HookMoved(transform.position);
                oldHookPos = transform.position;
            }
        }
    }

    public void ResetHook()
    {
        fired = false; hooked = false;
        mCollider.enabled = false;
        sprite.enabled = false;
        ropeRenderer.enabled = false;
        rb.isKinematic = false;
        transform.position = player.transform.position;
        transform.SetParent(player.transform);
        ropePositions.Clear();
        rb.linearVelocity = Vector2.zero;
        ropeSystem.ResetRope();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlayOneShot(hitAudio);
        transform.SetParent(collision.transform);
        mCollider.enabled = false;
        rb.isKinematic = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
        ropeRenderer.enabled = false;
        hooked = true;
        oldHookPos = transform.position;

        ropeSystem.ConnectRope(transform.position, ropePositions);

        //rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    private void UpdateRopePositions()
    {
        ropeRenderer.positionCount = 2 + ropePositions.Count;
        ropeRenderer.SetPosition(0, transform.position);

        for (var i = 0; i < ropePositions.Count; i++)
            ropeRenderer.SetPosition(i + 1, ropePositions[i]);

        ropeRenderer.SetPosition(ropePositions.Count + 1, player.transform.position);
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

        var result = Vector2.zero;
        var minDist = float.MaxValue;
        foreach(Vector2 path in allPaths) {
            var dist = Vector2.Distance(hit.point, polyCollider.transform.TransformPoint(path));
            if(dist < minDist){
                minDist = dist;
                result = polyCollider.transform.TransformPoint(path);
            }
        }
        return result;
    }
}
