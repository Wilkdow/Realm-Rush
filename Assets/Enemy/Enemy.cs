using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class Enemy : MonoBehaviour
{
    [SerializeField] int enemyBounty = 10;
    [SerializeField] int enemyWithdraw = 30;

    Bank bank;

    void Start()
    {
        bank = FindObjectOfType<Bank>();
    }

    public void EnemyDestroy()
    {
        if (bank == null) { return; }

        bank.Deposit(enemyBounty);
        gameObject.SetActive(false);
    }

    public void EnemyReachesEnd()
    {
        if (bank == null) { return; }

        bank.Withdraw(enemyWithdraw);
        gameObject.SetActive(false);
    }
}
