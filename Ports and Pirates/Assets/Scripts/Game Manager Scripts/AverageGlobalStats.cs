using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;

public class AverageGlobalStats : MonoBehaviour
{
    [SerializeField] int averageHappiness;
    [SerializeField] List<AverageResourceStats> resourceStats = new List<AverageResourceStats>();

    List<Resource> resourceList;
    [SerializeField] List<GameObject> allTowns= new List<GameObject>();

    int currentResourceIndex;
    private void Start()
    {
        allTowns = GameObject.FindGameObjectsWithTag("Town").ToList();
        GameObject.FindAnyObjectByType<EconomyManager>().OnWeekPass += AverageGlobalStats_OnWeekPass;

        resourceList = allTowns[0].GetComponent<ResourceTypesHandler>().resourceList;

        for (int i = 0; i < resourceList.Count;  i++)
        {
            resourceStats.Add(new AverageResourceStats());
            resourceStats[i].name = resourceList[i].name;
          
        }


    }

    private void Update()
    {
        var currentI = 0;
        foreach (var town in allTowns)
        {

            for (int i = 0; i < resourceList.Count; i++)
            {
                resourceStats[i].allPrices.Clear();
            }
        }
        foreach (var town in allTowns)
        {
           
            for (int i = 0; i < resourceList.Count; i++)
            {
                var localResourceList = town.GetComponent<ResourceTypesHandler>().resourceList;

                resourceStats[i].allPrices.Add(localResourceList[i].sellPrice);
                resourceStats[i].AveragePrice();
                currentI = i;
            }
        }

       


    }
    private void AverageGlobalStats_OnWeekPass(object sender, System.EventArgs e)
    {
      

       //swap this to happen in each order instead of in this loop
        var weeksPassed = 0;
        if(weeksPassed > 1)
        {
            for (int i = 0; i < resourceList.Count; i ++)
            {
                //resourceStats[i].allPrices.Clear();
               // resourceStats[i].averagePrice = 0;
            }
        }
        weeksPassed++;
    }


}

[System.Serializable]
public class  AverageResourceStats
{
    public string name;
    public float averagePrice;
    [HideInInspector]  public float averageStock;
      public List<float> allPrices = new List<float>();

    public void AveragePrice()
    {
        averagePrice = 0;
        for(int i = 0; i < allPrices.Count; i ++)
        {
            averagePrice += allPrices[i];
        }

       
        averagePrice /= allPrices.Count;
    }
}