using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Controller : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float boundaryX = 7.5f;
    public GameObject Bullets;
    public Transform firePoint;
    public float ScreenBounds;
    public GameObject bomb;

    // Update is called once per frame
    void Update()
    {
         if (Input.GetKeyDown(KeyCode.B))
        {
            Instantiate(bomb, firePoint.position, Quaternion.identity);
        }

        float moveInput = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector2.right * moveInput * moveSpeed * Time.deltaTime);

       
        float clampedX = Mathf.Clamp(transform.position.x, -boundaryX, boundaryX);
        transform.position = new Vector2(clampedX, transform.position.y);

        //shoot with space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(Bullets, firePoint.position, Quaternion.identity);
        }
    }
}
