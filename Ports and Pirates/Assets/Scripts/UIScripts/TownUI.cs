using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TownUI : MonoBehaviour
{
    [SerializeField] GameObject playerGameObject;
    [SerializeField] float maxInteractDistance;
    [SerializeField] bool isInShop;

    [SerializeField] GameObject promptText;

    [SerializeField] GameObject townMenuHomeScreen;

    [SerializeField] GameObject woodValueText;
    [SerializeField] GameObject rockValueText;
    [SerializeField] GameObject goldValueText;
    [SerializeField] GameObject popValueText;


    private void Update()
    {
        TryToActivateMenuPrompt();
        FindValueTexts();
        SetStockTextValues();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }

        playerGameObject.GetComponent<PlayerMovement>().isInShop = isInShop;
    }




    private void FindValueTexts()
    {
        //needs to be more modular
        woodValueText = GameObject.FindGameObjectWithTag("Wood Value Text");
        rockValueText = GameObject.FindGameObjectWithTag("Rock Value Text");
        goldValueText = GameObject.FindGameObjectWithTag("Gold Value Text");
        popValueText = GameObject.FindGameObjectWithTag("Pop Value Text");
    }

    private void SetStockTextValues()
    {
        if (isInShop && woodValueText != null)
        {
            //again, should be more modular
            woodValueText.GetComponent<TextMeshProUGUI>().text = "Wood....." + GetComponent<TownAgent>().woodStock;
            rockValueText.GetComponent<TextMeshProUGUI>().text = "Rock....." + GetComponent<TownAgent>().rockStock;
            goldValueText.GetComponent<TextMeshProUGUI>().text = "gold....." + GetComponent<TownAgent>().goldStock;
            popValueText.GetComponent<TextMeshProUGUI>().text = "Population: " + GetComponent<TownAgent>().population;
        }
        
    }


    private void OpenMenu()
    {
        Instantiate(townMenuHomeScreen, GameObject.Find("Canvas").transform);
    }
    public void CloseMenu()
    {
        isInShop = false;
        Destroy(GameObject.FindGameObjectWithTag("Town Menu"));
    }
    
    private void Awake()
    {
        InitializeVariables();
    }

    private void InitializeVariables()
    {
        playerGameObject = GameObject.Find("Player");
        promptText = GameObject.FindGameObjectWithTag("Prompt");

       
    }

    private void TryToActivateMenuPrompt()
    {
       if(Vector3.Distance(playerGameObject.transform.position, gameObject.transform.position) <= maxInteractDistance && !isInShop )
       {
            promptText.SetActive(true);
            if (Input.GetKeyDown(KeyCode.Return))
            {
                OpenMenu();
                isInShop = true;
            }
        }
        else
       {
            promptText.SetActive(false);
       }
    }
}
