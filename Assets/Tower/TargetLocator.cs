using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetLocator : MonoBehaviour
{
    Transform target;
    Transform[] towerHead;

    void Start()
    {
        target = FindObjectOfType<EnemyMover>().transform;
        towerHead = GetComponentsInChildren<Transform>();
    }

    void Update()
    {
        AimWeapon();
    }

    private void AimWeapon()
    {
        towerHead[2].LookAt(target);
    }
}
