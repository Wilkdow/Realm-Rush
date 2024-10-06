using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bank : MonoBehaviour
{
    [SerializeField] int startingCurrency = 100;
    [SerializeField] int currency = 0;
    public int Currency {  get { return currency; } }

    void Awake()
    {
        currency = startingCurrency;
    }
    
    public void Deposit(int amount)
    {
        currency += Mathf.Abs(amount);
    }    
    
    public void Withdraw(int amount)
    {
        currency -= Mathf.Abs(amount);
    }
}
