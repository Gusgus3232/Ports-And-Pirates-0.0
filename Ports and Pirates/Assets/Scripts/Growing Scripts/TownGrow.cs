using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TownGrow : MonoBehaviour
{



    [SerializeField] int townLevel = 0;

    public event EventHandler OnTownGrow;
    public event EventHandler OnTownShrink;

    ResourceTypesHandler stockStorage;
    EconomyManager manager;
    PopulationManager populationManager;


    public float growthPopulationThreshold;
    float previousPopThreshold;

    [SerializeField] float perGrowthPopMultiplier;

    public float growthResourceThreshold;
    float previousResourceThreshold = 0;
    [SerializeField] float perGrowthResourceMultiplier;

    [SerializeField] int weeksBeforeTownShrink;
    //Temporary stuff to display the bool
    public bool hasEnoughResources;


    public bool tempHasShrunk;
    private void Update()
    {
        hasEnoughResources = HasEnoughReources();
        DelayPriceChange();
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        manager = FindObjectOfType<EconomyManager>();
        stockStorage = GetComponent<ResourceTypesHandler>();

       populationManager = GetComponent<PopulationManager>();
      
        manager.OnWeekPass += Manager_OnWeekPass;
    }

    private void Manager_OnWeekPass(object sender, System.EventArgs e)
    {
       //THE LEGENDARY IF STATEMENT
       if(HasEnoughReources()  && populationManager.population > growthPopulationThreshold)
       {
            GrowTown();
       }

        TryToShrink();

    }

    private void TryToShrink()
    {
        int weeksWithoutPop = 0;

        if (isLowOnPopulation())
        {
            weeksWithoutPop++;
        }
        else
        {
            weeksWithoutPop = 0;
        }

        if (weeksWithoutPop > weeksBeforeTownShrink && townLevel > 0)
        {
            ShrinkTown();
        }
    }

    private void ShrinkTown()
    {
        OnTownShrink?.Invoke(this, EventArgs.Empty);


       
        Mathf.RoundToInt(growthPopulationThreshold /= perGrowthPopMultiplier);
        Mathf.RoundToInt(growthResourceThreshold /= perGrowthResourceMultiplier);

        previousPopThreshold /= perGrowthPopMultiplier;
        previousResourceThreshold /= perGrowthResourceMultiplier;


        townLevel--;
    }

    bool isLowOnPopulation()
    {
        bool hasEnoughPopulation;

        if( populationManager.population < previousPopThreshold)
        {
            hasEnoughPopulation = true;
        }else
        {
            hasEnoughPopulation = false;
        }    

        return hasEnoughPopulation;
    }    


    private bool HasEnoughReources()
    {
        bool hasEnoughReources = false;

        for(int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            var item = stockStorage.resourceList[i];
            if (item.stock >= growthResourceThreshold && item.resourceClassification == ResourceClassification.Material)
            {
                hasEnoughReources = true;
            }
            else if(item.resourceClassification == ResourceClassification.Material)
            {
                hasEnoughReources = false;
                break;
            }
        }
        return hasEnoughReources;
    }

    void DelayPriceChange()
    {
        //may need change.
        //if we dont need more of an item, it wont get more expensive
        for(int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].trueStock > GetComponent<CreateSellOrder>().sellStackSize)
            {
                stockStorage.resourceList[i].weeksSinceLastBuy = 0;
            }
           
        }
    }

    private void GrowTown()
    {
        OnTownGrow?.Invoke(this, EventArgs.Empty);

        previousPopThreshold = growthPopulationThreshold;
        previousResourceThreshold = growthResourceThreshold;

        Mathf.RoundToInt(growthPopulationThreshold *= perGrowthPopMultiplier);
        Mathf.RoundToInt(growthResourceThreshold *= perGrowthResourceMultiplier);

        townLevel++;
    }
}
