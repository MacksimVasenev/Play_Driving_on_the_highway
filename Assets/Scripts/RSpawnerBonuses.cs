using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Спавнер предметов

public class RSpawnerBonuses : MonoBehaviour
{
    public GameObject[] _bonus;
    public List<Transform> spawnBonus;

    void SpawnBonuses()
    {
        List<Transform> copiaspawnBonus = new List<Transform>(spawnBonus);

        for (int x = 0; x < _bonus.Length; x++)
        {
            if (copiaspawnBonus.Count == 0)
            {
                break;
            }

            var spawn = Random.Range(0, copiaspawnBonus.Count);
            Instantiate(_bonus[x], copiaspawnBonus[spawn].transform.position, _bonus[x].transform.rotation);
            copiaspawnBonus.RemoveAt(spawn);
        }
    }

    private void Start()
    {
        SpawnBonuses();
    }
}