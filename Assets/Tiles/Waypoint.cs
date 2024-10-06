using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] GameObject towerPrefab;
    GameObject parentTower;

    [SerializeField] bool isPlaceable;

    void Start()
    {
        parentTower = GameObject.Find("Towers");
    }

    void OnMouseDown()
    {
        if (isPlaceable)
        { 
            GameObject tower = Instantiate(towerPrefab, transform.position, Quaternion.identity);
            tower.transform.parent = parentTower.transform;

            isPlaceable = false;
        }
    }
}
