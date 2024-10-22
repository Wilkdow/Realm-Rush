using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int maxHitIncreasePoints = 10;
    [SerializeField] int difficultyRamp = 1;
    [SerializeField] int maxHitPoints = 5;
    [SerializeField] int currentHitPoints = 0;
    public int CurrentHitPoints { get { return currentHitPoints; } }

    Enemy enemyScript;

    void Awake()
    {
        enemyScript = GetComponent<Enemy>();
    }

    void OnEnable()
    {
        currentHitPoints = maxHitPoints;
    }

    void OnParticleCollision(GameObject other)
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        currentHitPoints--;

        if (currentHitPoints <= 0)
        {
            enemyScript.EnemyDestroy();
            if (maxHitPoints < maxHitIncreasePoints)
            {
                maxHitPoints += difficultyRamp;
            }
        }
    }
}
