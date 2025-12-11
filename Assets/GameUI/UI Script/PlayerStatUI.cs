using UnityEngine;
using TMPro;

public class PlayerStatUI : MonoBehaviour
{
    public TMP_Text LevelText;
    public TMP_Text HealthText;
    public TMP_Text StrengthText;
    public TMP_Text MoneyText;

    private PlayerStats playerStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();  
    }

    // Update is called once per frame
    void Update()
    {
        if(playerStats != null)
        {
            LevelText.text = "Level: " + playerStats.lvl;
        }

        if (HealthText != null)
        {
            HealthText.text = "Health: " + playerStats.currentHealth + " / " + playerStats.maxHealth;
        }

        if (StrengthText != null)
        {
            StrengthText.text = "Streagth: " + playerStats.strength;
        }

        if (MoneyText != null)
        {
            MoneyText.text = "Money: " + playerStats.currentMoney;
        }
    }
}
