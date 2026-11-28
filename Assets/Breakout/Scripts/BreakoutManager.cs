using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;
    
    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        BreakoutManager.Me = this;

        //This is the code for spawning bricks. It's not very good.
        //How could we make this spawn lots of bricks more efficiently?
        

        /*for (int i = 0;i < 10;i++)
        {
            float x = Random.Range(-8f, 8f);
            float y = Random.Range(0f, 4f);
            Instantiate(BrickPrefab, new Vector3(x, y, 0), Quaternion.identity);
        }

        /*for (int i = 0;i < 4;i++)
        {
            float x = Random.Range(-8f, 8f);
            Instantiate(BrickPrefab, new Vector3(x, 2, 0), Quaternion.identity);
        }

        float b = -8.0f;
        for (int i = 0;i < 8;i++)
        {
            Instantiate(BrickPrefab, new Vector3(b, 0, 0), Quaternion.identity);
            b = b + 2.5f;
        }*/

        float d = -1;
        for (int n = 0;n < 6;n++)
            {
                float c = -7f;
                
                for (int i = 0;i < 8;i++)
                {   
                    Instantiate(BrickPrefab, new Vector3(c, d, 0), Quaternion.identity);
                    c = c + 2.5f;
                    
                }

                d = d + 1;

            }
            
        
       
    



    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


    
}
