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
            // 如果找到了脚本，则对其造成 1 点伤害 (一次击打)
            // 您只需确保 maxHealth 在 DestructibleWall 中设置为 3
            wall.TakeDamage(1);

            // 立即禁用武器碰撞体，确保一次挥动只扣除 1 次生命值
            DisableDamageCollider();
        }

    }


}
