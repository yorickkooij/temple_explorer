using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Collector : MonoBehaviour
{
    private readonly List<Collectible> collected = new List<Collectible>();
    private Rigidbody2D rb;

    public float totalvalue = 0;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Collectible last = collected.Last<Collectible>();
            if (last != null)
            {
                last.OnDrop();
                last.transform.SetPositionAndRotation(transform.position,
                    Quaternion.FromToRotation(Vector3.zero, new Vector3(Random.value - 0.5f, Random.value - 0.5f, 0)));
                last.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                last.GetComponent<Rigidbody2D>().AddForce(new Vector2((Random.value - 0.5f) * 2f, 1f + Random.value), ForceMode2D.Impulse);
                last.GetComponent<Rigidbody2D>().AddTorque(Random.value - 0.5f);
                rb.mass -= last.Weight;
                totalvalue -= last.Value;

                collected.Remove(last);
            }

        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<Collectible>()!=null)
        {
            Collectible c = collision.gameObject.GetComponent<Collectible>();
            if (c.CanCollect())
            {
                c.OnCollect();
                collected.Add(c);
                rb.mass += c.Weight;
                totalvalue += c.Value;
            }
        }
    }
}
