using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Bullets : MonoBehaviour
{
    public float speed = 15f;
    public GameObject bomb;
    public Transform firePoint;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        if(transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyAddon>().TakeDamage();
            Destroy(gameObject);
        }

        else if (other.CompareTag("BlockFalling"))
        {
            other.transform.Rotate(0,0,90);
            Destroy(gameObject);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            Instantiate(bomb, firePoint.position, Quaternion.identity);
        }

    }

}

public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public bool isBomb = false; // Check this box in the Inspector ONLY on the Bomb prefab!

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        // Clean up off-screen shots
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Normal Laser hits an Enemy
        if (!isBomb && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyAddon>().TakeDamage();
            Destroy(gameObject);
        }
        // Bomb hits a Locked Block to clear space
        else if (isBomb && other.CompareTag("LockedBlock"))
        {
            Destroy(other.gameObject); // Delete the block
            Destroy(gameObject);       // Delete the bomb
        }
    }
}
