using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    [SerializeField]public int healthLvl = 10;
    public double maxHealth;
    public double currentHealth;


    Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void Start()
    {
        maxHealth = SetMaxHealthFromHealthLvl();
        currentHealth = maxHealth;
    }

    private double SetMaxHealthFromHealthLvl()
    {
        maxHealth = healthLvl * 80;
        return maxHealth;
    }

    public void TakeDamage(double damage)
    {
        currentHealth = currentHealth - damage;
        animator.Play("Damage");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animator.Play("Death");
        }
    }
}
