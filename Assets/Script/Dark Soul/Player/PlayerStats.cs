using UnityEngine;

public class PlayerStats : CharacterStats
{
    public int lvl = 1;
    public int strength;
    public int currentMoney;
    public int currentDmg;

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
        Debug.Log("Yes");
        animatorHandler.PlayTargetAnimation("Damage", true);
        ;       

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
            isDead = true;
            currentMoney = 0;
        }
    }
}
