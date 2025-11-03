using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HappinessManager : MonoBehaviour
{
    public float happiness = 1;
    [SerializeField] int maxHappiness;

    private void Update()
    {
        CapHappiness();
    }

    private void CapHappiness()
    {
        if (happiness > maxHappiness)
        {
            happiness = maxHappiness;
        }
        if( happiness < -maxHappiness)
        {
            happiness = -maxHappiness;
        }
    }

    public void AddHappiness(int amount)
    {
         happiness += amount;
    }
    public void SubtractHappiness(int amount)
    {
        happiness -= amount;
    }
}
