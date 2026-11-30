using UnityEngine;

public class BombPlus : MonoBehaviour
{
    public float speed = 12f;
    public bool isBomb = false; 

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
        if (!isBomb && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyAddon>().TakeDamage();
            Destroy(gameObject);
        }
        // Bomb hits a Locked Block to clear space
        else if (isBomb && other.CompareTag("BlockLocked") || other.CompareTag("BlockFalling"))
        {
            Destroy(other.gameObject); 
            Destroy(gameObject);       
        }
    }
}