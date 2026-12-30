using UnityEngine;

public class BulletScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {
            if (!other.gameObject.CompareTag("Bullet"))
            {
                Destroy(gameObject);
            } 

        }

       
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
