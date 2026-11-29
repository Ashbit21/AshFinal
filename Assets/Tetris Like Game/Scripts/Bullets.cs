using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Bullets : MonoBehaviour
{
    public float speed = 15f;
    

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

        else if (other.CompareTag("FallingBlock"))
        {
            other.transform.Rotate(0,0,90);
            Destroy(gameObject);
        }
    }

}
