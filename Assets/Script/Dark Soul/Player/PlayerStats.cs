using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int lvl = 1;
    public double maxHealth;
    public double currentHealth;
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
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth((float) currentHealth);
        animatorHandler.PlayTargetAnimation("Damage", true);

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
            currentMoney = 0;
        }
    }
}
