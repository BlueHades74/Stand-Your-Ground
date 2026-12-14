using System.Collections;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] spawns;
    private int enemyToSpawn;
    private int spawnPoint;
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
                spawnWaitTime -= 1;
                break;

            case > 1 and < 3:
                spawnWaitTime -= 0.5f;
                break;

            case > 4 and < 6:
                spawnWaitTime -= 0.5f;
                break;
                
            case > 9 and < 11:
                spawnWaitTime -= 0.25f;
                break;

            case > 14 and < 16:
                spawnWaitTime -= 0.25f;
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
