using System.Collections;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] spawns;
    private int enemyToSpawn;
    private int spawnPoint;
    private bool thousandScore;
    private bool twoThousandScore;
    private bool fiveThousandScore;
    private bool tenThousandScore;
    private bool fifteenThousandScore;
    [SerializeField] private float spawnWaitTime = 3;

    private void OnEnable()
    {
        UpdateScore.OnScoreUpdated += ChangeSpawnWaitTime;
    }

    private void OnDisable()
    {
        UpdateScore.OnScoreUpdated -= ChangeSpawnWaitTime;
    }

    private void Awake()
    {
        StartCoroutine(Spawn());
    }

    private void ChangeSpawnWaitTime(int score)
    {
        if (spawnWaitTime <= 0.5f) return;

        switch (score / 1000)
        {
            case > 0 and < 2:
                if (thousandScore) return;
                spawnWaitTime -= 1;
                thousandScore = true;
                break;

            case > 1 and < 3:
                if (twoThousandScore) return;
                spawnWaitTime -= 0.5f;
                twoThousandScore = true;
                break;

            case > 4 and < 6:
                if (fiveThousandScore) return;
                spawnWaitTime -= 0.5f;
                fiveThousandScore = true;
                break;
                
            case > 9 and < 11:
                if (tenThousandScore) return;
                spawnWaitTime -= 0.25f;
                tenThousandScore = true;
                break;

            case > 14 and < 16:
                if (fifteenThousandScore) return;
                spawnWaitTime -= 0.25f;
                fifteenThousandScore = true;
                break;
        }
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            enemyToSpawn = Random.Range(0, 100);

            spawnPoint = enemyToSpawn % spawns.Length;

            switch (enemyToSpawn)
            {
                case <= 75:
                    Instantiate(enemies[0], spawns[spawnPoint].position, spawns[spawnPoint].rotation);
                    break;

                case > 75:
                    Instantiate(enemies[1], spawns[spawnPoint].position, spawns[spawnPoint].rotation);
                    break;
            }

            yield return new WaitForSeconds(spawnWaitTime);
        }
    }
}
