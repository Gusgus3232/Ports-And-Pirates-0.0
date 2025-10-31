using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMarket : MonoBehaviour
{
    public int goldBalance;
    public float woodBalance;
    public float rockBalance;

   
    [SerializeField] bool isInShop;
    

    public GameObject[] allTowns;

    [SerializeField] float maxTownInteractionDistance;

    PlayerMovement moveScript;
    
    private void Awake()
    {
        allTowns = GameObject.FindGameObjectsWithTag("Town");
        moveScript = GetComponent<PlayerMovement>();
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        CheckForTown();
    }
    void CheckForTown()
    {
        foreach (GameObject go in allTowns)       
        {
            //The legendary If statement to see if were close enough and have tapped the town
           if(Vector3.Distance(go.transform.position, transform.position) < maxTownInteractionDistance)
            {

            }
           
        }
        
    }


}
