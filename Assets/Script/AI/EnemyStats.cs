using UnityEngine;

public class EnemyStats : CharacterStats
{
    Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = SetMaxHealthFromHealthLevel();
        currentHealth = maxHealth;
    }

    private double SetMaxHealthFromHealthLevel()
    {
        maxHealth = healthLevel * 10;
        return maxHealth;
    }

    public void TakeDamage(double damage)
    {
        if (isDead) return;

        currentHealth = currentHealth - damage;

        animator.Play("Damage");

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            animator.Play("Death");
            isDead = true;

            EnemyManager enemyManager = GetComponent<EnemyManager>();

            // change to dead state
            enemyManager.currentState = enemyManager.deadstate;

            // stop the ai movement
            enemyManager.navmeshAgent.enabled = false;
            enemyManager.enemyRigidBody.isKinematic = true;

            // close the collider - 
            Collider[] colliders = GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
                col.enabled = false;
        }
    }

}


