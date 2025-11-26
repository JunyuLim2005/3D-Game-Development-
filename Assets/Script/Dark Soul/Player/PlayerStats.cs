using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int healthLvl = 1;
    public int maxHealth;
    public int currentHealth;

    public HealthBar healthBar;
    AnimatorHandler animatorHandler;

    private void Awake()
    {
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
    }
    private void Start()
    {
        maxHealth = SetMaxHealthFromHealthLvl();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    private int SetMaxHealthFromHealthLvl()
    {
       maxHealth = healthLvl * 100;
        return maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth(currentHealth);
        animatorHandler.PlayTargetAnimation("Damage", true);

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
        }
    }
}
