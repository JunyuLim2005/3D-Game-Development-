using UnityEngine;
using System.Collections;

public class Spikes : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private float damageCooldown = 2f;

    private bool canDamage = true;

    private void OnTriggerStay(Collider other)
    {
        if (!canDamage) return; // 冷却中不造成伤害

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damage);
            StartCoroutine(DamageCooldown());
        }
    }

    private IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}
