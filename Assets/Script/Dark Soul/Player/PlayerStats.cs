using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : CharacterStats
{
    public int lvl = 1;
    public int strength;
    public int currentMoney;
    public int currentDmg;
    public TMP_Text CoinText;

    public HealthBar healthBar;
    AnimatorHandler animatorHandler;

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
        currentMoney = 0;
    }

    private void UpgradeStatByLvl()
    {
       maxHealth = lvl * 100;
       strength = lvl * 10;
    }

    public void calCurrentDmg(int dmg)
    {
        currentDmg = dmg;
    }

    public void AddCurrentMoney(int addON)
    {
        currentMoney += addON;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth(currentHealth); //healthBar no signal; 
        animatorHandler.PlayTargetAnimation("Damage", true);
        ;       

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
            isDead = true;
            currentMoney = 0;

            //DIsplay Defeat UI
            Respawn();
        }
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
        isDead = false;
        healthBar.SetCurrentHealth(currentHealth);
        gameObject.transform.position = GameObject.FindGameObjectWithTag("CampFire").transform.position;
    }

}
