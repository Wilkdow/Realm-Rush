using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] int turretPrice = 20;

    Bank bank;
    GameObject tower;

    public bool PlaceTower(Turret turret, Vector3 pos, GameObject parent, int currency)
    {
        bank = FindObjectOfType<Bank>();

        if (bank == null )
        { return false; }

        int futureCurrency = currency - turretPrice;
        if (currency > 0 && futureCurrency >= 0)
        {        
            tower = Instantiate(turret.gameObject, pos, Quaternion.identity);
            tower.transform.parent = parent.transform;

            bank.Withdraw(turretPrice);
            return true;
        }
        else { return false; }
    }
    
    public bool DestroyTower()
    {
        bank = FindObjectOfType<Bank>();

        if (bank == null )
        { return false; }

        Destroy(tower);
        bank.Deposit(turretPrice / 2);
        return true;
    }
}
