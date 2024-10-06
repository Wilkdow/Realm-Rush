using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] int turretPrice = 20;

    Bank bank;

    void Awake()
    {
        bank = FindObjectOfType<Bank>();
    }

    void OnEnable()
    {   
        bank.Withdraw(turretPrice);
    }
}
