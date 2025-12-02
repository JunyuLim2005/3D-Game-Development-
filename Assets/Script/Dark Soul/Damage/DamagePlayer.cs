using UnityEngine;

public class DamagePlayer : MonoBehaviour
{

    [SerializeField] public int damage = 25; 
    private void OnTriggerEnter(Collider other)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();

        if(stats != null)
        {
            stats.TakeDamage(damage);
        }
    }
}
