using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] Turret turret;
    GameObject parentTower;

    Bank bank;

    [SerializeField] bool isPlaceable;
    [SerializeField] bool isTurretPlaced = false;
    public bool IsPlaceable { get { return isPlaceable; } }

    GridManager gridManager;
    PathFinder pathFinder;
    Vector2Int coordinates = new Vector2Int();

    void Awake()
    {
        gridManager = FindObjectOfType<GridManager>();
        parentTower = GameObject.Find("Towers");
        bank = FindObjectOfType<Bank>();
        pathFinder = FindObjectOfType<PathFinder>();
    }

    void Start()
    {
        if (gridManager != null)
        {
            coordinates = gridManager.GetCoordsFromPos(transform.position);

            if(!isPlaceable)
            {
                gridManager.BlockNode(coordinates);
            }
        }
    }

    void OnMouseDown()
    {
        if (gridManager.GetNode(coordinates).isWalkable && !pathFinder.WillBlockPath(coordinates))
        {
            bool isPlaced = turret.PlaceTower(turret, transform.position, parentTower, bank.Currency);

            isPlaceable = !isPlaced;
            if(!isPlaced) { return; }
            StartCoroutine(TurretPlaced(true));
            gridManager.BlockNode(coordinates);
        }            
        if (isTurretPlaced)
        {
            bool isPlaced = turret.DestroyTower();

            isPlaceable = isPlaced;
            StartCoroutine(TurretPlaced(false));
            gridManager.UnblockNode(coordinates);
        }
    }

    IEnumerator TurretPlaced(bool tf)
    {
        yield return new WaitForSeconds(1f);
        isTurretPlaced = tf;
    }
}
