using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [SerializeField] Turret turret;
    [SerializeField] Turret turret2;
    GameObject parentTower;

    Bank bank;

    [SerializeField] bool isPlaceable;
    public bool IsPlaceable { get { return isPlaceable; } }
    [SerializeField] bool isTurretPlaced = false;

    ButtonManager buttonManager;
    GridManager gridManager;
    PathFinder pathFinder;
    Vector2Int coordinates = new Vector2Int();

    void Awake()
    {
        gridManager = FindObjectOfType<GridManager>();
        parentTower = GameObject.Find("Towers");
        bank = FindObjectOfType<Bank>();
        pathFinder = FindObjectOfType<PathFinder>();
        buttonManager = FindObjectOfType<ButtonManager>();
    }

    void Start()
    {
        if (gridManager != null)
        {
            coordinates = gridManager.GetCoordsFromPos(transform.position);

            if (!isPlaceable)
            {
                gridManager.BlockNode(coordinates);
            }
        }
    }

    void OnMouseDown()
    {
        if (!isTurretPlaced && gridManager != null)
        {
            switch (buttonManager.WhichTurret)
            {
                case 0:
                    PlaceTowerAndBlockNode(turret);
                    break;

                case 1:
                    PlaceTowerAndBlockNode(turret2);
                    break;
            }
        }
        else
        {
            switch (buttonManager.WhichTurret)
            {
                case 0:
                    DestroyTurretAndBlockNode(turret);
                    break;
                case 1:
                    DestroyTurretAndBlockNode(turret2);
                    break;
            }
        }
    }

    private void DestroyTurretAndBlockNode(Turret tower)
    {
        tower.DestroyTower();

        isPlaceable = true;
        StartCoroutine(TurretPlaced(false));
        gridManager.UnblockNode(coordinates);
        pathFinder.NotifyRecibers();
    }

    private void PlaceTowerAndBlockNode(Turret tower)
    {
        if (gridManager.GetNode(coordinates).isWalkable && !pathFinder.WillBlockPath(coordinates))
        {
            bool wasPlaced = tower.PlaceTower(tower.gameObject, transform.position, parentTower, bank.Currency);

            isPlaceable = !wasPlaced;
            if (wasPlaced)
            {
                StartCoroutine(TurretPlaced(true));
                gridManager.BlockNode(coordinates);
                pathFinder.NotifyRecibers();
            }
        }
    }

    IEnumerator TurretPlaced(bool tf)
    {
        yield return new WaitForSeconds(1f);
        isTurretPlaced = tf;
    }
}
