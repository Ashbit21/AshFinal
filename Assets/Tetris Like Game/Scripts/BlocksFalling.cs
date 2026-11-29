using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class BlocksFalling : MonoBehaviour
{
    public float fallSpeed = 1.0f; 
    public float floorY = -4.0f;   
    
    private float timer = 0f;
    private bool isLocked = false;

    void Update()
    {
        // Stop running code once the block has landed
        if (isLocked) return;

        // Count up time
        timer += Time.deltaTime;

        if (timer >= fallSpeed)
        {
            TryMoveDown();
            timer = 0f;
        }
    }

    void TryMoveDown()
    {
        // 1. Check if we reached the bottom floor
        if (transform.position.y <= floorY)
        {
            LockInPlace();
            return;
        }

        // 2. Look 1 unit straight down to see if another locked block is already there
        RaycastHit2D hit = Physics2D.Raycast(transform.position + Vector3.down, Vector2.zero);

        if (hit.collider != null && hit.collider.CompareTag("BlockLocked"))
        {
            // Something is below us! Stop and lock here.
            LockInPlace();
        }
        else
        {
            // Space is empty! Move down 1 square.
            transform.position += Vector3.down;
        }
    }

    void LockInPlace()
    {
        isLocked = true;
        gameObject.tag = "BlockLocked";

        // Tell the LineChecker to see if we just completed a row!
        FindFirstObjectByType<LineChecker>().CheckAllRows();
    }
}