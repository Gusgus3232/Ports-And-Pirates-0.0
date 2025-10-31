using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

public class TownGoldManager : MonoBehaviour
{
    public Dictionary<ResourceTypes, float> localSellPriceDict = new Dictionary<ResourceTypes, float>();
    public Dictionary<ResourceTypes, float> localBuyPriceDict = new Dictionary<ResourceTypes, float>();

   

    [SerializeField] List<float> localSellPriceList;

    CreateSellOrder createSellOrderScript;

    [Header("Buying Price Change Stuff")]

    public int goldBalance;

    private void Awake()
    {
      
        localSellPriceList = new List<float>();

       
    }
   
    private void Start()
    {
        GetComponent<CreateSellOrder>().OnSuccsesfulSell += TownGoldManager_OnSuccessfulSell;
    }

    private void TownGoldManager_OnSuccessfulSell(object sender, CreateSellOrder.OnSellEventArgs e)
    {
       // localSellPriceDict[e.sellOrder.resourceType] *= SellPriceIncreaseRate;   
    }

    void KeepPriceAboveZero()
    {
        for(int i = 0; i < localSellPriceList.Count; i++)
        {
            if (localSellPriceDict[(ResourceTypes)i] < 1f)
            {
                localSellPriceDict[(ResourceTypes)i] = 1;
            }
        }  
    }

    private void Update()
    {
        //temporary pseudoserialize
        localSellPriceList = localSellPriceDict.Values.ToList();
        KeepPriceAboveZero();
    }

    public void ChangeSellPrice(ResourceTypes type, float amount)
    {
        localSellPriceDict[type] *= amount;
    }

}