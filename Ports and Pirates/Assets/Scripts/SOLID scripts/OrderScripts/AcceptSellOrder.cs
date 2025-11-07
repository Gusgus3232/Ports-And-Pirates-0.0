using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AcceptSellOrder : MonoBehaviour
{
    List<GameObject> allTowns = new List<GameObject>();
    [SerializeField] List<GameObject> closeTowns = new List<GameObject>();

    [SerializeField] float closeTownDistance;
    public int currentShips;
    public int shipSlots = 1;

    TownGoldManager goldManager;
    FindCorrectResource resourceFinder;
    ResourceTypesHandler stockStorage;
    [SerializeField] string desiredResourceName;

    [SerializeField] GameObject merchantShip;

    [SerializeField] int weeksBeforePriceChange;
    [SerializeField] float sellPriceIncreaseMultiplier;
    [SerializeField] float sellPriceDecreaseMultiplier;
    [SerializeField] int sellStackSize;
    
    private void Awake()
    {
        AddTowns();
        goldManager = GetComponent<TownGoldManager>();
        resourceFinder = GetComponent<FindCorrectResource>();
        stockStorage = GetComponent<ResourceTypesHandler>();


    }
    private void Start()
    {
        EconomyManager manager = GameObject.FindAnyObjectByType<EconomyManager>();
        manager.OnWeekPass += Manager_OnWeekPass;
        sellStackSize = GetComponent<CreateSellOrder>().sellStackSize;
    }

    private void Manager_OnWeekPass(object sender, EventArgs e)
    {

    }


    private void Update()
    {
        LookForOrders();


        for (int i = 0; i < stockStorage.resourceList.Count; i++)
        {
            if (stockStorage.resourceList[i].weeksSinceLastBuy > weeksBeforePriceChange)
            {
                IncreasePrice(i);
            }
        }
    }

    public void SetDesiredResource(string r)
    {
        desiredResourceName = r;
    }


    void AddTowns()
    {
        allTowns = GameObject.FindGameObjectsWithTag("Town").ToList();

        foreach (GameObject go in allTowns)
        {
            if (Vector3.Distance(gameObject.transform.position, go.transform.position) < closeTownDistance && go != this.gameObject)
            {
                closeTowns.Add(go);
            }
        }
    }

    void LookForOrders()
    {
        List<SellOrder> closeOrders = new List<SellOrder>();
        foreach (var town in closeTowns)
        {
            CreateSellOrder orderScript;
            orderScript = town.GetComponent<CreateSellOrder>();

            //sifts through every order in every close town
            foreach (SellOrder order in orderScript.sellOrderList)
            {
                closeOrders.Add(order);
            }
        }



        foreach (SellOrder order in closeOrders.OrderBy(o => o.pricePerStack))
        {
            //basic proof of concept, will be updated
            if (order.pricePerStack <= stockStorage.resourceList[order.resourceIndex].buyPrice
                && order.resourceName == desiredResourceName
                && currentShips < shipSlots
                && order.pricePerStack < goldManager.goldBalance)
            {
                AcceptOrder(order);

                resourceFinder.currentSearchIteration = 0;
            }
            resourceFinder.currentSearchIteration++;
        }
        resourceFinder.currentSearchIteration = 0;

    }

    public void IncreasePrice(int index)
    {
        stockStorage.resourceList[index].buyPrice *= sellPriceIncreaseMultiplier;
        stockStorage.resourceList[index].weeksSinceLastBuy = 0;

    }
    void LowerPrice(int index)
    {
        stockStorage.resourceList[index].buyPrice *= sellPriceDecreaseMultiplier;
        stockStorage.resourceList[index].weeksSinceLastBuy = 0;
    }


    void AcceptOrder(SellOrder order)
    {
        //accepts orders if we havnt sent too many ships

        if (order.isPending == false)
        {
            order.isPending = true;
            order.buyer = this.gameObject;


            var ship = Instantiate(merchantShip);

            ship.GetComponent<NavMeshAgent>().Warp(transform.position);

            ship.GetComponent<MerchantShipMovement>().nodePos = order.location;
            ship.GetComponent<MerchantShipAcceptOrder>().currentOrder = order;
            ship.GetComponent<MerchantShipAcceptOrder>().currentOrder.orderID = order.orderID;

            var shipStockStrorage = ship.GetComponent<MerchantShipStockStorage>();

           
            for (int i = 0; i < stockStorage.resourceList.Count; i++)
            {
                shipStockStrorage.resourceList.Add(new Resource());
                shipStockStrorage.resourceList[i].stock = 0;
                shipStockStrorage.resourceList[i].name = stockStorage.resourceList[i].name;
            }
         


            ship.GetComponent<MerchantShipGoldManager>().goldBalance += order.pricePerStack;
            GetComponent<TownGoldManager>().goldBalance -= order.pricePerStack;


            currentShips++;
        }


    }



}
