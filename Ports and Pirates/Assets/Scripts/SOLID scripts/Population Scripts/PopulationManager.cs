using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopulationManager : MonoBehaviour
{
    ResourceTypesHandler stockStorage;
    EconomyManager economyManager;
    TownGrow townGrow;
    FoodHandler foodHandler;
    

    [Tooltip("How much to multiply Growth rate by weekly. will be updated every growth")]
    [SerializeField] float populationGrowthRateMultiplier;
    [SerializeField] float populationGrowthRate;
    [SerializeField] float lowFoodHappinessModifier;

    [Tooltip("Chance of population dying every week will be one out of this number")]
    [SerializeField] int weeklyDeathChance;
    public int population;

    private void Start()
    {
        InitializeScriptReferences();
        
        AddEvents();
       
    }

    private void InitializeScriptReferences()
    {
        stockStorage = GetComponent<ResourceTypesHandler>();
        economyManager = FindAnyObjectByType<EconomyManager>();
        townGrow = GetComponent<TownGrow>();
        foodHandler = GetComponent<FoodHandler>(); 
    }

    private void AddEvents()
    {
        economyManager.OnWeekPass += EconomyManager_OnWeekPass;
        townGrow.OnTownGrow += TownGrow_OnTownGrow;
        townGrow.OnTownShrink += TownGrow_OnTownShrink;
    }

   

    private void TownGrow_OnTownGrow(object sender, EventArgs e)
    {
        Debug.Log("This town IS big enouugh for the two of us!");
        populationGrowthRate *= populationGrowthRateMultiplier;
    }

    private void TownGrow_OnTownShrink(object sender, EventArgs e)
    {
        populationGrowthRate /= populationGrowthRateMultiplier;
    }
    void EconomyManager_OnWeekPass(object sender, EventArgs e)
    {
        CalculatePopulation();
    }

    private void CalculatePopulation()
    {
        if (foodHandler.hasEnoughFood)
        {
            population += (int)populationGrowthRate;
        }
        else
        {
            GetComponent<HappinessManager>().SubtractHappiness((int)lowFoodHappinessModifier);
            if(UnityEngine.Random.Range(0, weeklyDeathChance) == 0 )
            {
                population -= (int)populationGrowthRate;
            }
        }
    }


    void CapPopProduction()
    {
        //To do: limit the production, maybe if all the stocks are at least half of the growth threshold?
    }

    
}
