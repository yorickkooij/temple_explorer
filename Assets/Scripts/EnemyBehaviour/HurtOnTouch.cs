using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtOnTouch : MonoBehaviour
{
    public bool destroyOnCollision = false;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!enabled) return;
        if (collision.gameObject.GetComponent<Hurtable>() != null)
        {
            Hurtable h = collision.gameObject.GetComponent<Hurtable>();
            h.Hurt(gameObject);
        }
        if(destroyOnCollision)
                Destroy(gameObject);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!enabled) return;
        if (collision.gameObject.GetComponent<Hurtable>() != null)
        {
            Hurtable h = collision.gameObject.GetComponent<Hurtable>();
            h.Hurt(gameObject);
            if(destroyOnCollision)
                Destroy(gameObject);
        }
    }
}
