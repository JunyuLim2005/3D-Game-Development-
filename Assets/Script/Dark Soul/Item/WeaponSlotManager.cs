using UnityEngine;

public class WeaponSlotManager : MonoBehaviour
{
    PlayerManager playerManager;
    WeaponHolderSlot slot;

    [SerializeField] DamageCollider damageCollider; 

    private void Awake()
    {
        playerManager = GetComponent<PlayerManager>();

        Debug.Log("WeaponSlotManager Awake on: " + gameObject.name);
        WeaponHolderSlot[] weaponHolderSlots = GetComponentsInChildren<WeaponHolderSlot>();
       
        foreach(WeaponHolderSlot weaponSlot in weaponHolderSlots)
        {
            
            if (weaponSlot.isSlot)
            {
                
                slot = weaponSlot;
                if (slot == null)
                {
                    Debug.Log("slot null");
                }
                else
                {
                    Debug.Log("slot not null");
                }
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
        if (damageCollider == null)
            Debug.Log("DamageCollider not found on weapon prefab!");
    }

    public void OpenDamageCollider()
    {
        if (damageCollider != null)
        {
            Debug.Log("Collider On");
            damageCollider.EnableDamageCollider();
        }
        else
        {
            Debug.LogWarning("OpenDamageCollider called but damageCollider is null!");
        }

    }

    public void CloseDamageCollider()
    {
        if (damageCollider != null)
        {
            Debug.Log("Collider Off");
            damageCollider.DisableDamageCollider();
        }
        else
        {
            Debug.LogWarning("CloseDamageCollider called but damageCollider is null!");
        }
    }

    #endregion
}
