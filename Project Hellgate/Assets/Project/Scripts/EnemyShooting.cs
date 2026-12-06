using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{ 
    public Transform player;
    public GameObject bullet;
    private float shotcooldown;
    public float startShotCooldown;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shotcooldown = startShotCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = new Vector2(player.position.x - transform.position.x, player.position.y - transform.position.y);

        transform.up = direction;
        
        if(shotcooldown <= 0)
        {
            Instantiate(bullet, transform.position, transform.rotation);
            shotcooldown = startShotCooldown;
        }else
        {
           shotcooldown-= Time.deltaTime; 
        }
        
       
    } 


}
