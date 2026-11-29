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

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        
        //If I hit left, go left
        if (Keyboard.current.leftArrowKey.isPressed)
            pos += new Vector3(-moveSpeed * Time.deltaTime, 0, 0);
        //If I hit right, go right
        else if (Keyboard.current.rightArrowKey.isPressed)
            pos += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        
        //If I go off the edges of the screen, don't
        if (pos.x > ScreenBounds || pos.x < -ScreenBounds)
            pos.x = Mathf.Clamp(pos.x, -ScreenBounds, ScreenBounds);
        
        //Plug in the position I calculated to my transform
        transform.position = pos;

        //shoot with space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(Bullets, firePoint.position, Quaternion.identity);
        }
    }
}
