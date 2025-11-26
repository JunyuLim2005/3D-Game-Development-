using UnityEngine;

public class WeaponSlotManager : MonoBehaviour
{
    WeaponHolderSlot slot;

    private void Awake()
    {
        WeaponHolderSlot[] weaponHolderSlots = GetComponentsInChildren<WeaponHolderSlot>();
        foreach(WeaponHolderSlot weaponSlot in weaponHolderSlots)
        {
            if (weaponSlot.isSlot)
            {
                slot = weaponSlot;
            }
        }
    }

    public void LoadWeaponOnSlot(WeaponItem weaponItem)
    {
        slot.LoadWeaponModel(weaponItem);
    }

    public void UnLoadWeaponOnSlot(WeaponItem weaponItem)
    {
        slot.UnloadProcess(weaponItem);
    }
}
