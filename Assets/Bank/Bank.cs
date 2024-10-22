using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bank : MonoBehaviour
{
    [SerializeField] int startingCurrency = 100;
    [SerializeField] int currency = 0;
    public int Currency {  get { return currency; } }

    GoldBalance goldBalance;

    void Awake()
    {
        currency = startingCurrency;
        goldBalance = FindObjectOfType<GoldBalance>();
    }

    void Start()
    {
        goldBalance.UpdateCurrentBalance(currency);
    }

    public void Deposit(int amount)
    {
        currency += Mathf.Abs(amount);
        goldBalance.UpdateCurrentBalance(currency);
    }    
    
    public void Withdraw(int amount)
    {
        currency -= Mathf.Abs(amount);
        goldBalance.UpdateCurrentBalance(currency);

        if(currency < 0)
        {
            //Lose the game
            ReloadScene();
        }
    }

    void ReloadScene()
    {
        int currentIndexScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndexScene);
    }
}
