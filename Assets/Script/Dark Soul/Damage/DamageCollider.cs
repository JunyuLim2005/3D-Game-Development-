using UnityEngine;

public class DamageCollider : MonoBehaviour
{
    [SerializeField] public Collider dmgCollider;

    [SerializeField]public int currentWeaponDamage;
    private void Awake()
    {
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
                playerStats.TakeDamage(currentWeaponDamage);
            }
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyStatus enemyStats = other.GetComponent<EnemyStatus>();
            if (enemyStats != null)
            {
                enemyStats.TakeDamage(currentWeaponDamage);
            }
        }
    }
}
