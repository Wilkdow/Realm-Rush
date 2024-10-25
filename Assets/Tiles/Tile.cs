using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [SerializeField] Turret turret;
    GameObject parentTower;

    Bank bank;

    [SerializeField] bool isPlaceable;
    public bool IsPlaceable { get { return isPlaceable; } }
    [SerializeField] bool isTurretPlaced = false;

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
        if (!isTurretPlaced && gridManager != null)
        {
            if (gridManager.GetNode(coordinates).isWalkable && !pathFinder.WillBlockPath(coordinates))
            {
                bool wasPlaced = turret.PlaceTower(turret, transform.position, parentTower, bank.Currency);

                isPlaceable = !wasPlaced;
                if (wasPlaced)
                {
                    StartCoroutine(TurretPlaced(true));
                    gridManager.BlockNode(coordinates);
                    pathFinder.NotifyRecibers();
                }
            }
        }
        else
        {
            turret.DestroyTower();

            isPlaceable = true;
            StartCoroutine(TurretPlaced(false));
            gridManager.UnblockNode(coordinates);
            pathFinder.NotifyRecibers();
        }
    }

    IEnumerator TurretPlaced(bool tf)
    {
        yield return new WaitForSeconds(1f);
        isTurretPlaced = tf;
    }
}
