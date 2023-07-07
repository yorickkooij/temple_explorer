using DigitalRuby.Tween;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomCamera : MonoBehaviour
{
    public Transform currentCamPos;
    public float transitionSpeed = 1f;



    public void setNewCampos(Transform newpos)
    {
        if (currentCamPos == newpos)
            return;
        else
        {
            currentCamPos = newpos;
            TweenFactory.Tween(gameObject, transform.position, newpos.position, transitionSpeed, TweenScaleFunctions.SineEaseInOut,
                setPos, null);
        }
    }

    private void setPos(ITween<Vector3> obj)
    {
        // Debug.Log(obj.CurrentValue);
        transform.position = obj.CurrentValue;
    }

}
