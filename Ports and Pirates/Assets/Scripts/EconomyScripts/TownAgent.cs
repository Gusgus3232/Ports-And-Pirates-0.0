using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;

public class TownAgent : MonoBehaviour
{
    [Header("Stocks")]
    public float woodStock;
    public float rockStock;
    public float goldStock;
 

    [Header("selected town")]
    public bool isRockTown;
    public bool isWoodTown;
     bool isGoldTown;

    [Header("Base Growth requirements")]
    [SerializeField] float baseWoodForGrowth;
    [SerializeField] float baseRockForGrowth;
    [SerializeField] float baseGoldForGrowth;

   

    [Tooltip(" this is how much the multiplier will increase PER GROWTH")]
    [SerializeField] float PopGrowthMultiplierScaler;

     float finalWoodForGrowth;
     float finalRockForGrowth;
     float finalGoldForGrowth;
  


    [Header("other variables")]
    [SerializeField] int BaseProductionRate;
    EconomyManager economyManager;
    CreateSellOrder sellOrderScript;
     int townID;
    bool hasWoodSellOrder;
    bool hasRockSellOrder;


    public float population;
    [Tooltip(" this is how many resources the town needs to grow. Eg. 2 will double the amount needed each growth")]
    [SerializeField] float growthReqMultiplierScaler;

    [Header("population growth levels")]
    [SerializeField] float basePopulationGrowthLevel;
    float popGrowthMultiplier = 1;
    float finalPopulationGrowthLevel;

    float growthReqsMultiplier = 1;
 [Header("Items Needed")]
    [SerializeField] float woodNeededForGrowth;
    [SerializeField] float rockNeededForGrowth;

    [Header("Prices")]
    [SerializeField] float localWoodPrice;
    [SerializeField] float localRockPrice;

   


    private void Awake()
    {
        economyManager = GameObject.Find("Game Manager").GetComponent<EconomyManager>();
        economyManager.allTowns.Add(this);
        sellOrderScript = GetComponent<CreateSellOrder>();
        townID = gameObject.GetInstanceID();

        economyManager.OnWeekPass += EconomyManager_OnWeekPass;

    }

    private void EconomyManager_OnWeekPass(object sender, EventArgs e)
    {
       Produce();
       //CheckForGrowth();
       TryToSell();
        Debug.Log("WEKK PASSED IN AGENT");
    }

    void CalculateResourcesNeeded()
    {
        woodNeededForGrowth = finalWoodForGrowth - woodStock;
        rockNeededForGrowth = finalRockForGrowth - rockStock;

        if(rockNeededForGrowth < 0 ) rockNeededForGrowth = 0;
        if(woodNeededForGrowth < 0) woodNeededForGrowth = 0;
    }
    private void FixedUpdate()
    {
        CalculateResourcesNeeded();
      //  ManageGrowthMultiplier();

        
    }

    public void Produce()
    {
        if (isWoodTown)
        {
            woodStock += BaseProductionRate;
        }
        if(isRockTown)
        {
            rockStock += BaseProductionRate;
        }
    }

  

  
 
    public void TryToSell()
    {
        //this needs Working on very much so

        //wood one
        if (!isWoodTown && woodNeededForGrowth < woodStock &&!hasWoodSellOrder )
        {
            CreateWoodSellOrder();
            Debug.Log("FIRE GOT MORE WOOOOOD!");
        }

        //rock one
        if (!isRockTown && rockNeededForGrowth < rockStock && !hasRockSellOrder)
        {
            CreateRockSellOrder();
            Debug.Log("FIRE GOT MORE ROOOOOCK!");
        }
    }
    void CreateWoodSellOrder()
    {
      // sellOrderScript.CreateNewOrder(townID, economyManager.woodID, woodStock - woodNeededForGrowth, localWoodPrice);
        hasWoodSellOrder = true;
    } 
    void CreateRockSellOrder()
    {
        //sellOrderScript.CreateNewOrder(townID, economyManager.RockID, rockStock - rockNeededForGrowth, localRockPrice);
        hasRockSellOrder = true;
    }
    void CloseBuyOrder()
    {
    //work on this
    }
   
    
}
