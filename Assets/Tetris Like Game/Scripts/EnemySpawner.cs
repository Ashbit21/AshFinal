using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; 
    
    public int minGridX = -8;
    public int maxGridX = 8;
    public float topGridY = 17f; 

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(17f, 23f);
            yield return new WaitForSeconds(waitTime);

            int randomX = Random.Range(minGridX, maxGridX + 1);
            Vector2 spawnPos = new Vector2(randomX, topGridY);

            // Spawn the enemy
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
}