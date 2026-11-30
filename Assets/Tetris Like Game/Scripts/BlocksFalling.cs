using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class BlocksFalling : MonoBehaviour
{
    public float fallSpeed = 6.0f; 
    public float floorY = -4.0f;   
    
    private float timer = 0f;
    private bool isLocked = false;

    void Update()
    {
        // Stop running code once the block has landed
        if (isLocked) return;

        timer += Time.deltaTime;

        if (timer >= fallSpeed)
        {
            TryMoveDown();
            timer = 0f;
        }
    }

    void TryMoveDown()
    {
        // Check if we reached the bottom floor
        if (transform.position.y <= floorY)
        {
            LockInPlace();
            return;
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position + Vector3.down, Vector2.zero);

        if (hit.collider != null && hit.collider.CompareTag("BlockLocked"))
        {
            LockInPlace();
        }
        else
        {
            transform.position += Vector3.down;
        }
    }

    void LockInPlace()
    {
        isLocked = true;
        gameObject.tag = "BlockLocked";

        FindFirstObjectByType<LineChecker>().CheckAllRows();
    }
}