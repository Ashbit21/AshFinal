using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class EnemyAddon : MonoBehaviour
{
    public GameObject[] blocksPrefabs;
    public void TakeDamage()
    {
        int randomIndex = Random.Range(0, blocksPrefabs.Length);

        Vector2 spawnPos = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));

        Instantiate(blocksPrefabs[randomIndex], spawnPos, Quaternion.identity);
        Destroy(gameObject);
    }
}
