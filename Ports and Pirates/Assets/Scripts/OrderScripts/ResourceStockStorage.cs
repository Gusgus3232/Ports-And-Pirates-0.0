using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class ResourceStockStorage : MonoBehaviour
{
    public Dictionary<ResourceTypes, int> productionResourceStockDict = new Dictionary<ResourceTypes, int>();
    public Dictionary<ResourceTypes, int> trueResourceStockDict = new Dictionary<ResourceTypes, int>();

    [SerializeField] List<ResourceTypes> resourceTypesList;
    [SerializeField] List <int> resourceStocksList;
    CreateSellOrder sellOrderScript;

   private void Awake()
   {
        CreateDictionaries();
  
   }
    private void Start()
    {
                  sellOrderScript = GetComponent<CreateSellOrder>();
    }
    void CreateDictionaries()
    {

        for (int i = 0; i < System.Enum.GetValues(typeof(ResourceTypes)).Length; i++)
        {
            productionResourceStockDict.Add((ResourceTypes)i, 0);
            trueResourceStockDict.Add((ResourceTypes)i, 0); 
        }
    }
    public void AddToStocks(int amount, KeyValuePair<ResourceTypes, int> key)
    {
        productionResourceStockDict[key.Key] += amount;
    }

    private void Update()
    {
        //this shouldnt be in Update but im lazy
        PseudoSerializeDictionaries();
        TrackTrueResourceCounts();
    }

    private void TrackTrueResourceCounts()
    {
     
        for(int i = 0; i < trueResourceStockDict.Count; i++)
        {
            if(sellOrderScript != null)
            {
               // trueResourceStockDict[(ResourceTypes)i] = productionResourceStockDict[(ResourceTypes)i] + sellOrderScript.resourceExcessDict[(ResourceTypes)i];
            }
            
        }
    }

    void PseudoSerializeDictionaries()
    {
        resourceStocksList.Clear();
        resourceTypesList.Clear();

        //Temporary-ish thing to show the dictionary in the inspector
        foreach (var item in productionResourceStockDict)
        {
           
            resourceStocksList.Add(item.Value);

          
            resourceTypesList.Add(item.Key);
        }
    }
  
}
