using UnityEngine;

public class EnemyWeaponSlotManager : MonoBehaviour
{
    WeaponHolderSlot weaponHandSlot;

    DamageCollider damageCollider;

    public void LoadWeaponOnSlot(WeaponItem weapon, bool isSlot)
    {
        if (isSlot)
        {
            weaponHandSlot.LoadWeaponModel(weapon);
            LoadWeaponDamageCollider(true);
        }
    }

    public void LoadWeaponDamageCollider(bool isSlot)
    {
        if (isSlot)
        {
            damageCollider = weaponHandSlot.currentWeaponModel.GetComponent<DamageCollider>();
        }
        
    }

    public void OpenDamageCollider()
    {
        damageCollider.EnableDamageCollider();
    }

    public void CloseDamageCollider()
    {
        damageCollider.DisableDamageCollider();
    }
}
