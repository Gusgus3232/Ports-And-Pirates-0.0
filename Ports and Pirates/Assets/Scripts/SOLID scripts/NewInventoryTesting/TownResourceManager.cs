using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using static UnityEditor.Progress;

public class ResourceProductionManager : MonoBehaviour
{
    EconomyManager gameManager;
    ResourceTypesHandler stockStorage;
    TownGrow townGrow;

    [Header("Per-week exponential variables")]
    [SerializeField] float productionRate;
    [SerializeField] float productionRateMultiplier;

    [Header("Initial randomized values")]
    [SerializeField] float maxBaselineProductionCap;

    [SerializeField] float specializedTypeModifier;
    [SerializeField] float weakResourceModifier;

    [SerializeField] string specializedResourceName;
    [SerializeField] string omitedResourceName;


    private void Start()
    {
        stockStorage = GetComponent<ResourceTypesHandler>();
        townGrow = GetComponent<TownGrow>();
        townGrow.OnTownGrow += TownGrow_OnTownGrow;
        townGrow.OnTownShrink += TownGrow_OnTownShrink;
        GameManagerInit();

        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            stockStorage.resourceList[i].specialtyProductionRateMultipler = UnityEngine.Random.Range(0f, maxBaselineProductionCap);
        }
        SpecializeResource();
        OmitResource();
    }

    private void TownGrow_OnTownShrink(object sender, EventArgs e)
    {
        productionRate /= productionRateMultiplier;
    }

    private void TownGrow_OnTownGrow(object sender, EventArgs e)
    {
        productionRate *= productionRateMultiplier;
    }


    void OnWeekPass(object sender, EventArgs e)
    {
      ProduceStock();
    }

    void ProduceStock()
    {
        //add production amount to each item in stocks dictionary
        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
           stockStorage.resourceList[i].stock += Mathf.RoundToInt(productionRate * productionRateMultiplier * stockStorage.resourceList[i].specialtyProductionRateMultipler);
        }
    }
    void SpecializeResource()
    {
        int randomIndex = UnityEngine.Random.Range(0, stockStorage.resourceList.Count);
        stockStorage.resourceList[randomIndex].specialtyProductionRateMultipler = specializedTypeModifier;
        specializedResourceName = stockStorage.resourceList[randomIndex].name;
    }

    void OmitResource()
    {
        do
         {
            int randomIndex = UnityEngine.Random.Range(0, stockStorage.resourceList.Count);
            stockStorage.resourceList[randomIndex].specialtyProductionRateMultipler = weakResourceModifier;
            omitedResourceName = stockStorage.resourceList[randomIndex].name;

        } while (omitedResourceName == specializedResourceName);

    }

    private void GameManagerInit()
    {
        gameManager = GameObject.FindAnyObjectByType<EconomyManager>();
        gameManager.OnWeekPass += OnWeekPass;
    }

 
}
