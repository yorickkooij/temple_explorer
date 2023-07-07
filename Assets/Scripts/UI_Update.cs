using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Update : MonoBehaviour
{
    private GameObject player;
    private Collector playerCollector;
    private Rigidbody2D playerRB;
    private Hurtable playerHurtable;

    public Image heart1, heart2, heart3;
    public Text ValueText, WeightText;

    private float lastWeight = -1, lastValue = -1;
    private int lastLives = -1; 

    void Start(){
        player = GameObject.FindGameObjectWithTag("Player");
        playerCollector = player.GetComponent<Collector>();
        playerRB = player.GetComponent<Rigidbody2D>();
        playerHurtable = player.GetComponent<Hurtable>();
    }
    // Update is called once per frame
    void Update()
    {
        float weight = playerRB.mass;
        if(weight != lastWeight){
            WeightText.text = "" + Mathf.Round(weight * 10);
        }
        lastWeight = weight;

        float value = playerCollector.totalvalue;
        if(value != lastValue){
            ValueText.text = "" + (int)value;
        }
        lastValue = value;

        int lives = playerHurtable.lives;
        if(lives != lastLives){
            heart1.enabled = lives >= 1;
            heart2.enabled = lives >= 2;
            heart3.enabled = lives >= 3;
        }
        lastLives = lives;
    }
}
