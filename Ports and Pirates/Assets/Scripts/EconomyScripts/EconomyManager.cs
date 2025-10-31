using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EconomyManager : MonoBehaviour
{


    PlayerMovement playerScript;
    public float secondCounter;

    [Tooltip("Time (in seconds) until 1 week has passed. (only counts while player is moving!)")]
    public float weekLength;

    public List<TownAgent> allTowns;

 

    [Header("Identification")]
    public int woodID;
    public int RockID;

    public GameObject buyOrderPrefab;

    public event EventHandler OnWeekPass;

    private void Awake()
    {
        playerScript = GameObject.Find("Player").GetComponent<PlayerMovement>();

    }
    private void FixedUpdate()
    {
        CountWeek();
    }
    public void CountWeek()
    {
       
         secondCounter += Time.deltaTime;
        
        if (Input.GetKey(KeyCode.Space))
        {
            secondCounter += Time.deltaTime;
        }
        if(secondCounter >= weekLength)
        {
            OnWeekPass?.Invoke(this, EventArgs.Empty);
            secondCounter = 0;
        }
        
    }
}
