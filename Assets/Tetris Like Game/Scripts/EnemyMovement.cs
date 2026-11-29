using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float screenEdge = 8.5f;
    private float direction = 1f; // 1 means Right, -1 means Left

    void Update()
    {
        // Move sideways
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime);

        // Hit right wall -> go left and step down
        if (transform.position.x >= screenEdge)
        {
            direction = -1f;
            transform.position += Vector3.down * 0.5f;
        }
        // Hit left wall -> go right and step down
        else if (transform.position.x <= -screenEdge)
        {
            direction = 1f;
            transform.position += Vector3.down * 0.5f;
        }
    }
}