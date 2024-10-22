using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] Turret turret;
    GameObject parentTower;

    Bank bank;

    [SerializeField] bool isPlaceable;
    [SerializeField] bool isTurretPlaced = false;
    public bool IsPlaceable { get { return isPlaceable; } }


    void Start()
    {
        parentTower = GameObject.Find("Towers");
        bank = FindObjectOfType<Bank>();
    }

    void OnMouseDown()
    {
        if (isPlaceable)
        {
            bool isPlaced = turret.PlaceTower(turret, transform.position, parentTower, bank.Currency);

            isPlaceable = !isPlaced;
            StartCoroutine(TurretPlaced(true));
        }            
        if (isTurretPlaced)
        {
            bool isPlaced = turret.DestroyTower();

            isPlaceable = isPlaced;
            StartCoroutine(TurretPlaced(false));
        }
    }

    IEnumerator TurretPlaced(bool tf)
    {
        yield return new WaitForSeconds(1f);
        isTurretPlaced = tf;
    }
}
