using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] GameObject towerPrefab;
    GameObject parentTower;

    Bank bank;

    [SerializeField] bool isPlaceable;
    public bool IsPlaceable { get { return isPlaceable; } }


    void Start()
    {
        parentTower = GameObject.Find("Towers");
        bank = FindObjectOfType<Bank>();
    }

    void OnMouseDown()
    {
        if (bank.Currency <= 0) { return; }
        if (isPlaceable)
        {
            GameObject tower = Instantiate(towerPrefab, transform.position, Quaternion.identity);
            tower.transform.parent = parentTower.transform;

            isPlaceable = false;
        }
    }
}
