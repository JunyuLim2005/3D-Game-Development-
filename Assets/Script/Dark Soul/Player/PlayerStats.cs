using UnityEngine;

public class PlayerStats : CharacterStats
{
    public int lvl = 1;
    public int strength;
    public int currentMoney;
    public double currentDmg;

    public HealthBar healthBar;
    AnimatorHandler animatorHandler;

    private void Awake()
    {
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
    }
    private void Start()
    {
        UpgradeStatByLvl();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth((float)maxHealth);
        currentMoney = 0;
    }

    private void UpgradeStatByLvl()
    {
       maxHealth = lvl * 100;
       strength = lvl * 10;
    }

    public void calCurrentDmg(double dmg)
    {
        currentDmg = dmg;
    }

    public void AddCurrentMoney(int addON)
    {
        currentMoney += addON;
    }

    public void TakeDamage(double damage)
    {
        if (isDead) return;
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth((float) currentHealth); //healthBar no signal; 
        Debug.Log("Animator: " + animatorHandler.name);
        animatorHandler.PlayTargetAnimation("Damage", true);
        Debug.Log("Dmg = true");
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
