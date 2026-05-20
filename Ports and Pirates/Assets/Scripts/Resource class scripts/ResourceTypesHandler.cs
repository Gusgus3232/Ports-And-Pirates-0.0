using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceTypesHandler : MonoBehaviour
{
    public List<Resource> resourceList = new List<Resource>();
    public int defaultItemPrice;



    private void Awake()
    {
        for (int i = 0; i < resourceList.Count; i++)
        {
            resourceList[i].buyPrice = defaultItemPrice;
            resourceList[i].sellPrice = defaultItemPrice;
        }
    }
    private void Start()
    {
     
        var manager = GameObject.FindAnyObjectByType<EconomyManager>();
        manager.OnWeekPass += Manager_OnWeekPass;
    }
    private void Update()
    {
        
        foreach (Resource r in resourceList)
        {

            r.SetTrueStock();

            //round sellprice to 1
            if(r.sellPrice < 1)
            {
                r.sellPrice = 1;
            }
        }

    }

    private void Manager_OnWeekPass(object sender, System.EventArgs e)
    {
        for(int i = 0; i < resourceList.Count; i++)
        {
            if (resourceList[i].currentSellOrderAmount > 0)
            {
                resourceList[i].weeksSinceLastSell++;
            }
        
          resourceList[i].weeksSinceLastBuy++;
        }
    }
}

[System.Serializable]
public class Resource
{
    public string name;

    public ResourceClassification resourceClassification = new ResourceClassification();

    public int trueStock;
  
    public int stock, excessStock;

    [Header("Prices")]
    public float sellPrice;
    public float buyPrice;

    [HideInInspector]
    public float specialtyProductionRateMultipler;
    [HideInInspector]
    public int currentSellOrderAmount;
  
    public float weeksSinceLastSell, weeksSinceLastBuy;
  

    public void SetTrueStock()
    {
        trueStock = excessStock + stock;
    }
}

public enum ResourceClassification
{
    Material,
    Food,
    Luxery,
}
