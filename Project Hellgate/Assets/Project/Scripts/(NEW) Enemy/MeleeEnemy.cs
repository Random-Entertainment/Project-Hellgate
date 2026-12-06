using Unity.VisualScripting;
using UnityEngine;

public class MeleeEnemy : EnemyMain
{
      
    
     public float cooldown = 3; 
     

     private float timer;
    // Update is called once per frame
   
    void Update()
    { 

        timer += Time.deltaTime; 

        if (timer >= cooldown) 
        {
        Vector2 moveDirection = (Vector2)player.transform.position - (Vector2)transform.position;
        moveScript.SetMoveDirection(moveDirection.normalized); 

        timer = 0;
        } 
         
       
    } 
    
}