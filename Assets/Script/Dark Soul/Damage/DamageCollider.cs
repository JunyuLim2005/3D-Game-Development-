using UnityEngine;

public class DamageCollider : MonoBehaviour
{
    public Collider dmgCollider;
    PlayerStats playerStats;

    [SerializeField] public double currentDamage;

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
        Debug.Log("TAG: " + other.tag);
        if(other.CompareTag("Player"))
        {
            PlayerStats playerStats = other.GetComponent<PlayerStats>();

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
    }
}
