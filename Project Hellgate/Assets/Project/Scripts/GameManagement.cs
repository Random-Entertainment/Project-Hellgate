using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class GameManagement : MonoBehaviour
{
    [SerializeField] Image HPFill;
    [SerializeField] TextMeshProUGUI playerHealthText;
    public float playerHealth;
    public float decayAmount;
    public float invulnTimer;
    public float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = invulnTimer;
        HPFill.fillAmount = playerHealth / 100;
        playerHealthText.SetText(playerHealth.ToString());
        StartCoroutine(Decay());
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHealth <= 0)
        {
            GameOver();
        }
    }

    // Reduces the player's health by decayAmount every second
    IEnumerator Decay()
    {
        yield return new WaitForSecondsRealtime(1f);
        while (playerHealth > 0)
        {
            playerHealth -= decayAmount;
            HUDUpdate();
            yield return new WaitForSecondsRealtime(1f);
        }
    }

    public IEnumerator Invuln()
    {
        while (timer < invulnTimer)
        {
            timer += Time.deltaTime;
            Debug.Log(timer);
            yield return null;
        }
        yield break;
    }

    // Updates the HUD to show the player's current health - made public to be accessible to other scripts
    public void HUDUpdate()
    {
        HPFill.fillAmount = playerHealth / 100;
        playerHealthText.SetText(playerHealth.ToString());
    }

    // Game Over logic. Currently reloads the active scene - can be expanded on in a later build.
    void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
