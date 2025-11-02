using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class FindCorrectResource : MonoBehaviour
{
    [SerializeField]
    SearchingState searchingState;
    [SerializeField]
    string desiredResource;
    List<Resource> resourcesOfCorrectType = new List<Resource>();
    ResourceTypesHandler stockStorage;
    AcceptSellOrder acceptSellOrder;

    FoodHandler foodHandler;
    TownGrow townGrow;


   



    public int currentSearchIteration;
    public enum SearchingState
    {
        LookingForResource,
        lookingForFood,
        LookingForLuxery,
    }
    
    private void Start()
    {
        stockStorage = GetComponent<ResourceTypesHandler>();

        //default initialization
        searchingState = SearchingState.LookingForResource;
        acceptSellOrder = GetComponent<AcceptSellOrder>();

        townGrow = GetComponent<TownGrow>();
        foodHandler = GetComponent<FoodHandler>();

        GameObject.FindAnyObjectByType<EconomyManager>().OnWeekPass += FindCorrectResource_OnWeekPass;
    }

    private void FindCorrectResource_OnWeekPass(object sender, EventArgs e)
    {
        SelectSearchingState();
    }

    private void Update()
    {

        switch (searchingState)
        {
            case SearchingState.LookingForResource:
                SearchForResource(ResourceClassification.Material);
                break;
            case SearchingState.lookingForFood:
                SearchForResource(ResourceClassification.Food);
                break;
            case SearchingState.LookingForLuxery:
                SearchForResource(ResourceClassification.Luxery);
                break;

        }
    }

    private void SelectSearchingState()
    {
        if(!foodHandler.hasEnoughFood)
        {
            searchingState = SearchingState.lookingForFood;
        }else if(!townGrow.hasEnoughResources)
        {
            searchingState = SearchingState.LookingForResource;
        }else
        {
            searchingState = SearchingState.LookingForLuxery;
        }
    }

    public void UpdateSearchIteration(int amount)
    {
        currentSearchIteration += amount;
    }

    private void SearchForResource(ResourceClassification type)
    { 

        foreach(var item in stockStorage.resourceList)
        {
            if (item.resourceClassification == type)
            {
                resourcesOfCorrectType.Add(item);
            }
         
        }

        for(int i = 0; i < resourcesOfCorrectType.Count; i++)
        {
            desiredResource = resourcesOfCorrectType.OrderBy(x => x.trueStock).ToList()[currentSearchIteration].name;
            acceptSellOrder.SetDesiredResource(desiredResource);
        }

        resourcesOfCorrectType.Clear();
        
    }
}
