using System.Collections;
using UnityEngine;

public class Spear : MonoBehaviour
{
    public Animator anim;
    public int damage = 25;
    private bool isActive = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isActive) return;
        if (!other.CompareTag("Player")) return;

        isActive = true;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            anim.SetTrigger("Up");
            stats.TakeDamage(damage);
        }

        
        StartCoroutine(ResetTrap());
    }

    IEnumerator ResetTrap()
    {
        yield return new WaitForSeconds(2f);
        anim.SetTrigger("Down");
        isActive = false;
    }
}
