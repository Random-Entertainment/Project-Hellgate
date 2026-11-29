using UnityEngine;
using System.Collections;

public class EnemyMain : MonoBehaviour
{
    protected Movement moveScript; // protected allows child scripts to see and change this
    protected RangeAim aimScript;
    protected GameObject player;
    public float playerDamage;
    public GameManagement gameManager;
    [SerializeField] float contactTimer;
    float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveScript = GetComponent<Movement>();
        aimScript = GetComponent<RangeAim>();
        timer = contactTimer;

        // auto finds player object through PlayerInput script
        global::PlayerInput inputScript = Object.FindAnyObjectByType<global::PlayerInput>();
        player = inputScript.gameObject;
    }

    // health/damage function will go here
    void OnCollisionEnter2D(Collision2D other)
    {       
        if (other.gameObject == player && timer >= contactTimer)
        {
            Debug.Log("Enemy Touched Player");
            gameManager.playerHealth -= playerDamage;
            gameManager.HUDUpdate();
            timer = 0;
            StartCoroutine(ContactEnabled());
        }
    }

    IEnumerator ContactEnabled()
    {
        while (timer < contactTimer)
        {
            timer += Time.deltaTime;
            Debug.Log(timer);
            yield return null;
        }
        yield break;
    }
}
