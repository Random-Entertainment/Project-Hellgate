using System.Numerics;
using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{ 
    public float speed; 
    private GameObject player; 
    private Rigidbody2D rb;

    public EnemyBulletScript(Rigidbody2D rb)
    {
        this.rb = rb;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Obsolete]
    void Start()
    { 
        rb = GetComponent<Rigidbody2D>(); 
        player = GameObject.FindGameObjectWithTag("Player"); 

        UnityEngine.Vector3 direction = player.transform.position - transform.position;  
        rb.velocity = new UnityEngine.Vector2(direction.x, direction.y).normalized * speed;
    } 

    private void OnCollisionEnter2D(Collision2D collision)
    {
            Destroy(gameObject);
           
        
    }

    // Update is called once per frame
    void Update()
    {
     
    }
}

internal class vector3
{
}