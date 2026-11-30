using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 12f;
    public float screenEdge = 8.5f;
    private float direction = 1f; // 1 is Right, -1 is Left

    void Update()
    {
        // Sideways
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);

        // Move right then move left and go down
        if (transform.position.x >= screenEdge)
        {
            direction = -1f;
            transform.position += Vector3.down * 0.5f;
        }
        // Move left then move right and go down
        else if (transform.position.x <= -screenEdge)
        {
            direction = 1f;
            transform.position += Vector3.down * 0.5f;
        }
    }
}