using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    [SerializeField]public int healthLvl = 10;
    public int maxHealth;
    public int currentHealth;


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

    private int SetMaxHealthFromHealthLvl()
    {
        maxHealth = healthLvl * 80;
        return maxHealth;
    }

    public void TakeDamage(int damage)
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
