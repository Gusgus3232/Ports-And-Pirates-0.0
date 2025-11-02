using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodHandler : MonoBehaviour
{
    ResourceTypesHandler stockStorage;
    EconomyManager economyManager;
    List<Resource> foodResourceList = new List<Resource>();

    [SerializeField] float foodConsumptionMultiplier;


    public bool hasEnoughFood = true;

    private void Awake()
    {
        stockStorage = GetComponent<ResourceTypesHandler>();
        economyManager = FindAnyObjectByType<EconomyManager>();
    }

    private void Start()
    {
        InitializeList();
        economyManager.OnWeekPass += EconomyManager_OnWeekPass;
    }

    private void EconomyManager_OnWeekPass(object sender, EventArgs e)
    {
        ConsumeFood();
    }

    private void InitializeList()
    {
        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].resourceClassification == ResourceClassification.Food)
            {
                foodResourceList.Add(stockStorage.resourceList[i]);
            }

        }
    }
    private void Update()
    {
        CheckFood();
        
    }

    private void CheckFood()
    {
        for (int i = 0; i < foodResourceList.Count; i++)
        {
            if (foodResourceList[i].trueStock <= GetComponent<CreateSellOrder>().sellStackSize)
            {
                hasEnoughFood = false;
                
            }
            else
            {
                hasEnoughFood = true;
            }


            if (foodResourceList[i].stock <= 0)
            {
                foodResourceList[i].stock = 0;
            }
            if(foodResourceList[i].excessStock <= 0)
            {
                foodResourceList[i].excessStock = 0;
            }
        }
    }

    void ConsumeFood()
    {
        var population = GetComponent<PopulationManager>().population;

        int amountToRemove;
        amountToRemove = (int)((float)population * foodConsumptionMultiplier);

        for (int i = 0; i < foodResourceList.Count; i++)
        {
            if (foodResourceList[i].trueStock >= 0)
            {
                if (foodResourceList[i].stock > 0)
                {

                    foodResourceList[i].stock -= amountToRemove;

                }else if (foodResourceList[i].excessStock > 0)
                {
                    foodResourceList[i].excessStock -= amountToRemove;
                }    
            }
          
        }

    }
}
