using UnityEngine;

public class DamageCollider : MonoBehaviour
{
    public Collider dmgCollider;
    PlayerStats playerStats;

    [SerializeField] public int currentDamage = 25;

    private void Awake()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        dmgCollider = GetComponent<Collider>();
        dmgCollider.isTrigger = true;
        dmgCollider.enabled = false;
    }

    public void EnableDamageCollider()
    {
        dmgCollider.enabled = true;

    }

    public void DisableDamageCollider()
    {
        dmgCollider.enabled = false;

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        { 

            if(playerStats != null)
            {
                playerStats.TakeDamage(currentDamage);
            }
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyStats enemyStats = other.GetComponent<EnemyStats>();
            if (enemyStats != null)
            {
                currentDamage = playerStats.currentDmg;
                enemyStats.TakeDamage(currentDamage);
            }
        }

        DestructibleWall wall = other.GetComponent<DestructibleWall>();

        if (wall != null)
        {
            wall.TakeDamage(1);

            DisableDamageCollider();
        }

    }


}
