using UnityEngine;

public class WeaponSlotManager : MonoBehaviour
{
    PlayerManager playerManager;
    WeaponHolderSlot slot;

    [SerializeField] DamageCollider damageCollider; 

    private void Awake()
    {
        playerManager = GetComponent<PlayerManager>();

        WeaponHolderSlot[] weaponHolderSlots = GetComponentsInChildren<WeaponHolderSlot>();
       
        foreach(WeaponHolderSlot weaponSlot in weaponHolderSlots)
        {
            
            if (weaponSlot.isSlot)
            {
                
                slot = weaponSlot;
                
            }
        }
    }

    #region Handle Weapon
    public void LoadWeaponOnSlot(WeaponItem weaponItem)
    {
        
        slot.LoadWeaponModel(weaponItem);
        LoadWeaponDamageCollider();
    }

    public void UnLoadWeaponOnSlot(WeaponItem weaponItem)
    {
        slot.UnloadProcess(weaponItem);
    }

    public void HiddenWeaponOnSlot(WeaponItem weaponItem, bool status)
    {
        slot.HideWeaponProcess(weaponItem,status);
    }

    private void LoadWeaponDamageCollider()
    {
        damageCollider = slot.currentWeaponModel.GetComponentInChildren<DamageCollider>();
    }

    public void OpenDamageCollider()
    {
        if (damageCollider != null)
        {
            damageCollider.EnableDamageCollider();
        }

    }

    public void CloseDamageCollider()
    {
        if (damageCollider != null)
        {
            damageCollider.DisableDamageCollider();
        }
    }

    #endregion
}
