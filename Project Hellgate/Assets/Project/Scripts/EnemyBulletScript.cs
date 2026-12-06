using System.Numerics;
using UnityEngine;

public class EnemyBulletScript : MonoBehaviour
{ 
    private GameObject player; 
    private Rigidbody2D rb; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        player = GameObject.FindGameObjectWithTag("Player");
        
        
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
