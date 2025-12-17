using UnityEngine;

public class EnemyStats : CharacterStats
{
    PlayerStats playerStats;
    Animator animator;
    EnemyManager enemyManager;
    public int deadMoney = 50;

    private void Awake()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        animator = GetComponentInChildren<Animator>();
    }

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

    public void TakeDamage(int damage)
    {
        //if state = isDead, return(donot take dmg)
        if (isDead) return;

        currentHealth = currentHealth - damage;

        animator.Play("Damage");

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            var characterStats = player.GetComponent<CharacterStats>();
            if (characterStats != null)
            {
                enemyManager = GetComponentInParent<EnemyManager>();
                if (enemyManager != null)
                    enemyManager.currentTarget = characterStats;
            }
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animator.Play("Death");
            isDead = true;

            EnemyManager enemyManager = GetComponent<EnemyManager>();
           

            //Change to dead state
            enemyManager.currentState = enemyManager.deadstate;
            playerStats.currentMoney += deadMoney;

            //Stop the enemy movement
            enemyManager.navmeshAgent.enabled = false;
            enemyManager.enemyRigidBody.isKinematic = true;

            //Close the collider - 
            Collider[] colliders = GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
                col.enabled = false;
        }
    }

}


