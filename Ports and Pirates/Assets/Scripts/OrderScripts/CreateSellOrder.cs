using System;
using System.Collections;
using System.Collections.Generic;

using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class CreateSellOrder : MonoBehaviour
{
    public List<SellOrder> sellOrderList;

    public int sellStackSize;

   
    ResourceTypesHandler stockStorage;
    TownGoldManager goldManager;
    EconomyManager economyManager;

    [SerializeField] int maxSellOrderAmount;

    [SerializeField] int weeksBeforePriceChange;

    [SerializeField] float priceIncreaseMultiplier;
    [SerializeField] float priceLowerMultiplier;

    public event EventHandler<OnSellEventArgs> OnSuccsesfulSell;


    SellOrder currentOrder;

    TownGrow townGrow;

    private void Start()
    {
        OnSuccsesfulSell += CreateSellOrder_OnSuccsesfulSell;
        goldManager = GetComponent<TownGoldManager>();
        stockStorage = GetComponent<ResourceTypesHandler>();
        townGrow = GetComponent<TownGrow>();

        economyManager = GameObject.FindAnyObjectByType<EconomyManager>();
        economyManager.OnWeekPass += EconomyManager_OnWeekPass; 
    }

    private void EconomyManager_OnWeekPass(object sender, EventArgs e)
    {
   
    }

    private void CreateSellOrder_OnSuccsesfulSell(object sender, OnSellEventArgs e)
    {
          
    }

    private void Update()
    {
      
        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].stock > townGrow.growthResourceThreshold + sellStackSize)
            {
                TransferExcessResoruces(i);
            }
        }
        TryToSell();
        LowerPrice();
    }

    void TryToSell()
    {
        for(int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].excessStock > townGrow.growthResourceThreshold + (sellStackSize * stockStorage.resourceList[i].currentSellOrderAmount) &&
                stockStorage.resourceList[i].currentSellOrderAmount <= maxSellOrderAmount)
            {
               CreateResourceSellOrder(i, (int)stockStorage.resourceList[i].sellPrice);
               stockStorage.resourceList[i].currentSellOrderAmount ++;   
            }
        }
    }//test
    void TransferExcessResoruces(int itemIndex)
    {
        int amountToTransfer = stockStorage.resourceList[itemIndex].stock - (int)townGrow.growthResourceThreshold;

        stockStorage.resourceList[itemIndex].excessStock += amountToTransfer;
        stockStorage.resourceList[itemIndex].stock -= amountToTransfer;
    }

    private void CreateResourceSellOrder(int itemIndex, int price)
    {
        SellOrder sellOrder = new SellOrder();

        sellOrder.pricePerStack = price;
        sellOrder.resourceName = stockStorage.resourceList[itemIndex].name;
        sellOrder.location = transform.position;
        sellOrder.seller = this.gameObject;
        sellOrder.orderID = Guid.NewGuid().ToString();
        sellOrder.resourceIndex = itemIndex;

        sellOrder.economyManager = GameObject.FindAnyObjectByType<EconomyManager>();
        sellOrder.trackTime();

        sellOrderList.Add(sellOrder);
    }



    public class OnSellEventArgs : EventArgs
    {
        public SellOrder sellOrder;

    }

    public void RecieveShip(GameObject merchant, String orderID)
    {
        foreach (var order in sellOrderList)
        {
            if(order.orderID == orderID)
            {
                currentOrder = order;
                //current order --
                stockStorage.resourceList[currentOrder.resourceIndex].currentSellOrderAmount --;

                foreach (var item in sellOrderList)
                {
                    if(item.orderID == currentOrder.orderID)
                    {
                        sellOrderList.Remove(item);
                        IncreasePrice(item.resourceIndex);
                        
                        break;
                    }
                }
                break;
            }
        }

        

        OnSellEventArgs eventArg = new OnSellEventArgs();
        eventArg.sellOrder = currentOrder;
        OnSuccsesfulSell?.Invoke(gameObject, eventArg);
    }    

    void IncreasePrice(int itemIndex)
    {
        //increase sell price when we sell something
        stockStorage.resourceList[itemIndex].sellPrice *= priceIncreaseMultiplier;
    }

    void LowerPrice()
    {
        //directly lowers sell order
        foreach (SellOrder order in sellOrderList)
        {
            if (order.weeksPassed >= weeksBeforePriceChange && !order.isPending)
            {
                sellOrderList.Remove(order);
                stockStorage.resourceList[order.resourceIndex].currentSellOrderAmount--;
                Debug.Log("Lowering Price");
                break;
            }
        }

    
        for(int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].weeksSinceLastSell > weeksBeforePriceChange)
            {
                //handle in resource script
                stockStorage.resourceList[i].sellPrice *= priceLowerMultiplier;
                stockStorage.resourceList[i].weeksSinceLastSell = 0f;
            }
        }
    }
}



//this is a sell order

[System.Serializable]
public class SellOrder
{
    public string resourceName;
    public int pricePerStack;
    public int resourceIndex;
    public bool isPending;
    public GameObject buyer;
    public GameObject seller;
    public Vector3 location;
    public string orderID;
    public EconomyManager economyManager;


    public int weeksPassed;
    public void trackTime()
    {
        economyManager.OnWeekPass += EconomyManager_OnWeekPass;
    }

    private void EconomyManager_OnWeekPass(object sender, EventArgs e)
    {
        weeksPassed++;
    }
}


