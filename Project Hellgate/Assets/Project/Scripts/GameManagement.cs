using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class GameManagement : MonoBehaviour
{
    [SerializeField] Image HPFill;
    [SerializeField] TextMeshProUGUI playerHealthText;
    [SerializeField] GameObject winScreen;
    public float playerMaxHealth;
    public float playerCurrentHealth;
    public float decayAmount;
    public float invulnTimer;
    public float timer;
    public int enemyCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Debug logic if the player's max health is not set. Safe to remove after all levels are built.
        if (playerCurrentHealth == 0)
        {
            Debug.Log("You forgot to set the player's max. health value.");
        }

        playerCurrentHealth = playerMaxHealth;
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        HPFill = GameObject.Find("PlayerHeartFill").GetComponentInChildren<Image>(); 
        playerHealthText = GameObject.Find("PlayerHealthText").GetComponentInChildren<TextMeshProUGUI>();
        winScreen = GameObject.Find("WinScreen");
        winScreen.SetActive(false);
        timer = invulnTimer;
        HPFill.fillAmount = playerCurrentHealth / 100;
        playerHealthText.SetText(playerCurrentHealth.ToString());
        StartCoroutine(Decay());        
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerCurrentHealth <= 0)
        {
            GameOver();
        }
        if (enemyCount <= 0)
        {
            WinLogic();
        }
    }

    // Reduces the player's health by decayAmount every second
    IEnumerator Decay()
    {
        yield return new WaitForSeconds(1f);
        while (playerCurrentHealth > 0)
        {
            playerCurrentHealth -= decayAmount;
            HUDUpdate();
            yield return new WaitForSeconds(1f);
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
        if (playerCurrentHealth > playerMaxHealth)
        {
            playerCurrentHealth = playerMaxHealth;
        }
                   HPFill.fillAmount = playerCurrentHealth / 100;
        playerHealthText.SetText(playerCurrentHealth.ToString());
    }

    // Game Over logic. Currently reloads the active scene - can be expanded on in a later build.
    void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void WinLogic()
    {
        winScreen.SetActive(true);
        Time.timeScale = 0;
    }
}
