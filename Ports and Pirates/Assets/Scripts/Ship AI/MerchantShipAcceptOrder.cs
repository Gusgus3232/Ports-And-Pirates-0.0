using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static UnityEditor.Progress;

public class MerchantShipAcceptOrder : MonoBehaviour
{
    public bool hasAccepted;
    MerchantShipMovement movement;
    MerchantShipGoldManager goldManager;
    CreateSellOrder sellerScript;
    public SellOrder currentOrder;

    [SerializeField] float distanceBeforeReturn;

    ResourceTypesHandler sellerStockStorage;
    

    TownGoldManager sellerGoldManager;


    // Start is called before the first frame update
    void Start()
    {
        movement = GetComponent<MerchantShipMovement>();
        goldManager = GetComponent<MerchantShipGoldManager>();

        var stockStorage = GetComponent<MerchantShipStockStorage>();
        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            stockStorage.resourceList[i].stock = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(gameObject.transform.position, currentOrder.location) <= 2)   
        {
            AcceptOrder();
        }
        if(hasAccepted == true)
        {
            ReturnHome();
        }
    }

    private void AcceptOrder()
    {
      
        if(hasAccepted == false)
        {
           
            sellerScript = currentOrder.seller.GetComponent<CreateSellOrder>();
            sellerStockStorage = currentOrder.seller.GetComponent<ResourceTypesHandler>();
            sellerGoldManager = currentOrder.seller.GetComponent<TownGoldManager>();

            int itemIndex = currentOrder.resourceIndex; 

            // Add/Delete items
            
            sellerStockStorage.resourceList[itemIndex].excessStock -= sellerScript.sellStackSize;
            GetComponent<MerchantShipStockStorage>().resourceList[itemIndex].stock += sellerScript.sellStackSize;


            //add delete gold
            sellerGoldManager.goldBalance += currentOrder.pricePerStack;
            GetComponent<MerchantShipGoldManager>().goldBalance -= currentOrder.pricePerStack;

            sellerScript.RecieveShip(gameObject, currentOrder.orderID);

            //tell parent town
            currentOrder.buyer.GetComponent<AcceptSellOrder>().currentShips--;

            
            hasAccepted = true;
        }
       
        
        
       
    }

    private void ReturnHome()
    {
        GetComponent<MerchantShipMovement>().nodePos = currentOrder.buyer.transform.position;
        if (Vector2.Distance(gameObject.transform.position, currentOrder.buyer.transform.position) <= distanceBeforeReturn)
        {
            currentOrder.buyer.GetComponent<TownGoldManager>().goldBalance += goldManager.goldBalance;


            currentOrder.buyer.GetComponent<ResourceTypesHandler>().resourceList[currentOrder.resourceIndex].stock 
                += GetComponent<MerchantShipStockStorage>().resourceList[currentOrder.resourceIndex].stock;



            var ordersDict = sellerScript.sellOrderList;

            // remove the sell order

            for (int i = 0; i < ordersDict.ToList().Count; i++)
            {
                if (ordersDict[i].orderID == currentOrder.orderID)
                {
                  sellerScript.sellOrderList.Remove(sellerScript.sellOrderList[i]);
                    break;
                }
            }
            Debug.Log("Ship Destroyed");

            currentOrder.buyer.GetComponent<AcceptSellOrder>().IncreasePrice(currentOrder.resourceIndex);
            Destroy(gameObject);
         
        }
    }
}
