using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Turret : MonoBehaviour
{
    [SerializeField] int turretPrice = 20;
    [SerializeField] float buildDelay = 0.5f;

    Bank bank;
    GameObject tower;

    void Start()
    {
        StartCoroutine(Build());
    }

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
    
    public void DestroyTower()
    {
        bank = FindObjectOfType<Bank>();

        if (bank == null && tower == null)
        { return; }

        Destroy(tower);
        bank.Deposit(turretPrice / 2);
    }

    IEnumerator Build()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
            foreach(Transform grandchild in child)
            {
                grandchild.gameObject.SetActive(false);
            }
        }

        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
            yield return new WaitForSeconds(buildDelay);
            foreach (Transform grandchild in child)
            {
                grandchild.gameObject.SetActive(true);
            }
        }
    }
}
