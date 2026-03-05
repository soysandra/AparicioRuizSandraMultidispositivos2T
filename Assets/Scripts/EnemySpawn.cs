using UnityEngine;
using System.Collections;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;

    void Start()
    {
        Time.timeScale = 1f; // IMPORTANTE
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        Camera cam = Camera.main;

        float halfWidth = cam.orthographicSize * cam.aspect;
        float randomX = Random.Range(-halfWidth, halfWidth);
        float spawnY = cam.transform.position.y - cam.orthographicSize - 1f;

        Vector3 spawnPos = new Vector3(randomX, spawnY, 0);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
