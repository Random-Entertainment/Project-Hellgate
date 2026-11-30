using UnityEngine;

public class EnemyMain : MonoBehaviour
{
    protected Movement moveScript; // protected allows child scripts to see and change this
    protected RangeAim aimScript;
    protected GameObject player;
    public float playerDamage;
    public GameManagement gameManager;
    public int maxHP;
    int currentHP;
    [SerializeField] float healthAwarded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManagement>();
        currentHP = maxHP;
        moveScript = GetComponent<Movement>();
        aimScript = GetComponent<RangeAim>();

        // auto finds player object through PlayerInput script
        global::PlayerInput inputScript = Object.FindAnyObjectByType<global::PlayerInput>();
        player = inputScript.gameObject;
    }

    // health/damage function will go here
    void OnCollisionEnter2D(Collision2D other)
    {       
        if (other.gameObject == player && gameManager.timer >= gameManager.invulnTimer)
        {
            Debug.Log("Enemy Touched Player");
            gameManager.playerCurrentHealth -= playerDamage;
            gameManager.HUDUpdate();
            gameManager.timer = 0;
            StartCoroutine(gameManager.Invuln());
        }

        if (other.gameObject.CompareTag("Bullet"))
        {
            currentHP--;
            if (currentHP <= 0)
            {
                // Add logic to increase player's score here in the future
                gameManager.playerCurrentHealth += healthAwarded;
                gameManager.HUDUpdate();
                gameManager.enemyCount--;
                Destroy(gameObject);
            }
        }
    }
}
