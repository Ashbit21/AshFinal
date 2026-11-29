using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class BlocksFalling : MonoBehaviour
{
    public float fallInterval = 0.8f;
    public float floorY = -4f;
    private float timer = 0f;
    private bool isLocked = false;

    void Update()
    {
        if (isLocked) return;

        timer += Time.deltaTime;

        if (timer >= fallInterval)
        {
            MoveDown();
            timer = 0f;
        }
    }

    void MoveDown()
    {
        transform.position += Vector3.down;

        if (transform.position.y <= floorY)
        {
            BlockLocked();
        }
    }

    void BlockLocked()
    {
        isLocked = true;
        
        gameObject.tag = "BlockLocked"; 
    }
}
