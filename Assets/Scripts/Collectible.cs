using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DigitalRuby.Tween;

public class Collectible : MonoBehaviour
{
    public float Weight, Value, animFloat, animSpeed;

    private Rigidbody2D rb;
    private Collider2D cd;
    private Vector3 ogPosition;

    private bool collectedOnce = false;

    private float coolDownTill = 0f;

    private float lastx;
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.mass = Weight;
        rb.isKinematic = true;
        ogPosition = transform.position;

        cd = GetComponent<Collider2D>();
        audioSource = GetComponentInParent<AudioSource>();

        lastx = (Random.value-0.5f) * 2 *  Mathf.PI; // randomize offset of animation
    }

    // Update is called once per frame
    void Update()
    {
        if (!collectedOnce)
        {
            lastx += animSpeed * Time.deltaTime;
            if (lastx > 3.14159265f) lastx -= 6.28318531f;
            transform.position = ogPosition + new Vector3(0, animFloat * Mathf.Sin(lastx), 0);
        }

    }

    public void OnCollect()
    {
        audioSource.pitch = 0.75f + Random.value * 0.5f;
        audioSource.Play();
        collectedOnce = true;
        gameObject.SetActive(false);
    }
    public void OnDrop()
    {
        gameObject.SetActive(true);
        cd.enabled = true;
        rb.WakeUp();
        rb.isKinematic = false;
        coolDownTill = Time.time + 0.5f;
        gameObject.layer = LayerMask.NameToLayer("StandableObject");
    }
    public bool CanCollect()
    {
        return Time.time > coolDownTill;
    }

    static float Sin(float x)
    {
        float sin;
        if (x < 0)
        {
            sin = x * (1.27323954f + 0.405284735f * x);

            if (sin < 0)
                sin = sin * (-0.255f * (sin + 1) + 1);
            else
                sin = sin * (0.255f * (sin - 1) + 1);
        }
        else
        {
            sin = x * (1.27323954f - 0.405284735f * x);

            if (sin < 0)
                sin = sin * (-0.255f * (sin + 1) + 1);
            else
                sin = sin * (0.255f * (sin - 1) + 1);
        }
        return sin;
    }
}
