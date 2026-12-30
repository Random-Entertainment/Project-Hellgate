using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyBulletDamage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter2D(Collider2D other)
    {
        {

            if (!other.CompareTag("Player"))
            {
                return;
            }
            Destroy(other.gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 

           
        } 



    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
