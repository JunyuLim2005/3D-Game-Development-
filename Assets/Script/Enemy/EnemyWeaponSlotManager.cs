using UnityEngine;

public class EnemyWeaponSlotManager : MonoBehaviour
{
    public DamageCollider weaponDamageCollider;

    private void Awake()
    {
        weaponDamageCollider = GetComponentInChildren<DamageCollider>();
    }

    public void OpenDamageCollider()
    {
        weaponDamageCollider.EnableDamageCollider();
    }

    public void CloseDamageCollider()
    {
        weaponDamageCollider.DisableDamageCollider();
    }
}
