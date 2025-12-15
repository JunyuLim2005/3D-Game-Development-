using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerStats : CharacterStats
{
    public int lvl = 1;
    public int strength;
    public int currentMoney;
    public int currentDmg;
    public TMP_Text CoinText;
    public int maxHealthGem = 0;
    public int strengthGem = 0;


    public HealthBar healthBar;
    AnimatorHandler animatorHandler;

    //respawn mark
    public static bool needRespawn = false;

    private void Awake()
    {
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
        healthBar = FindAnyObjectByType<HealthBar>();

    }
    private void Start()
    {
        UpgradeStatByLvl();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        currentMoney = 999;

        if(needRespawn)
        {
            Respawn();
            needRespawn = false;
        }
    }

    private void UpgradeStatByLvl()
    {
        maxHealth = lvl * 100 + maxHealthGem * 20;
        strength = lvl * 10 + strengthGem * 10;
    }

    public void calCurrentDmg(int dmg)
    {
        currentDmg = dmg;
    }

    public void AddCurrentMoney(int addON)
    {
        currentMoney += addON;
    }

    public void SetCurrentHealth(int damage)
    {
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth(currentHealth); //healthBar no signal; 
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        SetCurrentHealth(damage);
        animatorHandler.PlayTargetAnimation("Damage", true);
        ;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
            isDead = true;
            currentMoney = 0;

            //DIsplay Defeat UI
            //Respawn();
            if(BlackOutTransition.Instance != null)
            {
                BlackOutTransition.Instance.StartBlackOut();
            }
            else
            {
                SceneManager.LoadScene(5);
            }
            
        }
    }

    public void LvlUpUpdate(int lvlupCoin)
    {
        UpgradeStatByLvl();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        currentMoney -= lvlupCoin;
    }

    public void Respawn()
    {
        
        currentHealth = maxHealth;
        isDead = false;
        healthBar.SetCurrentHealth(currentHealth);
        gameObject.transform.position = GameObject.FindGameObjectWithTag("CampFire").transform.position;
    }

}