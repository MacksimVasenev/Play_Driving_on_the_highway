using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Спавнер препядствий

public class RandomSpawn : MonoBehaviour
{
    public GameObject[] balls;
    public List<Transform> spawnPoints;

    void SpawnBalls()
    {
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < balls.Length; i++)
        {
            if (availablePoints.Count == 0)
            {
                break;
            }

            var spawnIndex = Random.Range(0, availablePoints.Count);
            Instantiate(balls[i], availablePoints[spawnIndex].transform.position, Quaternion.identity);
            availablePoints.RemoveAt(spawnIndex);
        }
    }

    private void Start()
    {
        SpawnBalls();
    }
}