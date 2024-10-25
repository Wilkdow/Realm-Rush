using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] [Range(0f, 5f)] float enemySpeed;

    List<Node> path = new List<Node>();

    Enemy enemyScript;
    GridManager gridManager;
    PathFinder pathFinder;

    void OnEnable()
    {
        StartPosition();
        RecalculatePath(true);
    }

    void Awake()
    {
        enemyScript = GetComponent<Enemy>();
        gridManager = FindObjectOfType<GridManager>();
        pathFinder = FindObjectOfType<PathFinder>();
    }

    void RecalculatePath(bool resetPath)
    {
        Vector2Int coordinates = new Vector2Int();

        if(resetPath)
        {
            coordinates = pathFinder.StartCoords;
        }
        else
        {
            coordinates = gridManager.GetCoordsFromPos(transform.position);
        }

        StopAllCoroutines();
        path.Clear();
        path = pathFinder.GetNewPath(coordinates);
        StartCoroutine(FollowPath());
    }

    private void StartPosition()
    {
        transform.position = gridManager.GetPosFromCoords(pathFinder.StartCoords);
    }

    IEnumerator FollowPath()
    {
        for(int i = 1; i < path.Count; i++)
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = gridManager.GetPosFromCoords(path[i].coordinates);
            float travelPercent = 0f;

            transform.LookAt(endPos);

            while (travelPercent < 1f)
            {
                travelPercent += enemySpeed * Time.deltaTime;
                transform.position = Vector3.Lerp(startPos, endPos, travelPercent);
                yield return new WaitForEndOfFrame();
            }
        }
        enemyScript.EnemyReachesEnd();
    }
}
