using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Setup")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    [Header("Respawn Settings")]
    public float respawnDelay = 2f; // Respan timer

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool[] respawnPending; //Respawn timer for each enemy

    void Start()
    {
        respawnPending = new bool[spawnPoints.Length]; // creates the list for all enemies
        SpawnAllEnemies();
    }

    void Update()
    {
        CheckAndRespawn();
    }

    void SpawnAllEnemies() // This function is spawning all enemies in the same time
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
            activeEnemies.Add(newEnemy);
        }
    }

    void CheckAndRespawn()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            // When enemy is missing and there is no timer for respawn start respowning each enemy individualy
            if (activeEnemies[i] == null && !respawnPending[i])
            {
                StartCoroutine(RespawnEnemy(i));
            }
        }
    }
    // this function starts the timer for each enemy separately, after time passeed spawns enemy what was missing
    IEnumerator RespawnEnemy(int index)
    {
        respawnPending[index] = true; 

        yield return new WaitForSeconds(respawnDelay);

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoints[index].position, spawnPoints[index].rotation);
        activeEnemies[index] = newEnemy;

        respawnPending[index] = false;
    }
}
