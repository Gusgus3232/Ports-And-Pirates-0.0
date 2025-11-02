using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuxeryHandler : MonoBehaviour
{
    ResourceTypesHandler stockStorage;
    EconomyManager economyManager;
    List<Resource> luxeryItemList = new List<Resource>();

    public int luxeryVariety;

    [SerializeField] float luxeryConsumptionMultiplier;

    public bool hasEnoughLuxeryItems = true;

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
        ConsumeLuxery();
    }

    private void InitializeList()
    {
        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].resourceClassification == ResourceClassification.Luxery)
            {
                luxeryItemList.Add(stockStorage.resourceList[i]);
            }
        }
    }
    private void Update()
    {
        CheckLuxery();

        SetHappiness();
    }

    private void CheckLuxery()
    {
        luxeryVariety = 0;
        for (int i = 0; i < luxeryItemList.Count; i++)
        {

            //make variety a percentage of how many luxery items are in the list
            if (luxeryItemList[i].trueStock >= GetComponent<CreateSellOrder>().sellStackSize)
            {
                luxeryVariety++;
            }

            if(luxeryVariety > 0)
            {
                hasEnoughLuxeryItems = true;
            }
            else
            {
                hasEnoughLuxeryItems = false;
            }
           


            if (luxeryItemList[i].stock <= 0)
            {
                luxeryItemList[i].stock = 0;
            }
            if (luxeryItemList[i].excessStock <= 0)
            {
                luxeryItemList[i].excessStock = 0;
            }
        }
    }

    void ConsumeLuxery()
    {
        var population = GetComponent<PopulationManager>().population;

        int amountToRemove;
        amountToRemove = (int)((float)population * luxeryConsumptionMultiplier);

        for (int i = 0; i < luxeryItemList.Count; i++)
        {
            if (luxeryItemList[i].trueStock >= 0)
            {
                if (luxeryItemList[i].stock > 0)
                {

                    luxeryItemList[i].stock -= amountToRemove;

                }
                else if (luxeryItemList[i].excessStock > 0)
                {
                    luxeryItemList[i].excessStock -= amountToRemove;
                }
            }

        }

    }

    void SetHappiness()
    {

    }
}


