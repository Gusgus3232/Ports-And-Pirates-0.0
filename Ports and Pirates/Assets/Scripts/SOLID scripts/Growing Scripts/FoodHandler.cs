using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodHandler : MonoBehaviour
{
    ResourceTypesHandler stockStorage;

    List<Resource> foodResourceList;
    private void Awake()
    {
        stockStorage = GetComponent<ResourceTypesHandler>();
    }

    private void Start()
    {
        InitializeList();
       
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
        for(int i = 0;i < foodResourceList.Count;i++)
        {
            
        }
    }
}
