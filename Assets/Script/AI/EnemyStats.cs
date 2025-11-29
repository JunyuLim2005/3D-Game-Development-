using UnityEngine;

public class EnemyStats : CharacterStats
{

    Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = SetMaxHealthFromHealthLevel();
        currentHealth = maxHealth;
    }

    private int SetMaxHealthFromHealthLevel()
    {
        maxHealth = healthLevel * 10;
        return maxHealth;
    }

    public void Update()
    {
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animator.Play("death1");
        }

    }

    public void TakeDamege(int damage)
    {
        currentHealth = currentHealth - damage;

        animator.Play("gethit1");

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animator.Play("death1");
        }
    }
}


