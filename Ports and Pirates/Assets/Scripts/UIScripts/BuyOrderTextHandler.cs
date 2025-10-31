using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
public class BuyOrderTextHandler : MonoBehaviour
{
    [SerializeField] EconomyManager economyManager;
    [SerializeField] TextMeshProUGUI orderText;
    private void Awake()
    {
        InitializeVariables();
        SetText();
    }

    private void InitializeVariables()
    {
        economyManager = GameObject.Find("Game Manager").GetComponent<EconomyManager>();
        orderText = GetComponent<TextMeshProUGUI>();
    }

    void SetText()
    {
        //The glorious line to set buy order text
        
       // orderText.text = "Seller ID:" + economyManager.allBuyOrders.LastOrDefault()[0].ToString() + " Item: " + ConvertItemIDToString(economyManager.allBuyOrders.LastOrDefault()[1])
       //     + " Quantity: " + economyManager.allBuyOrders.LastOrDefault()[2].ToString() + " Price: " + economyManager.allBuyOrders.LastOrDefault()[3].ToString();
  
    }
    string ConvertItemIDToString(float itemID)
    {
        //add to this if commodities are added
        if (itemID == 1)
        {
            return ("WOOD");
        }
        if (itemID == 2)
        {
            return ("ROCK");
        }
        else
        {
            return null;
        }
    }


}
