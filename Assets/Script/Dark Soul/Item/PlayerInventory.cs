using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    PlayerManager playerManager;
    InputHandler inputHandler;
    WeaponSlotManager weaponSlotManager;

    public WeaponItem weapon;

    private void Awake()
    {
        weaponSlotManager = GetComponentInChildren<WeaponSlotManager>();
        playerManager = GetComponentInChildren<PlayerManager>();
        inputHandler = GetComponentInChildren<InputHandler>();
        weaponSlotManager.LoadWeaponOnSlot(weapon);
    }

    public void HandleWeapon()
    {
        //if (inputHandler.weaponFlag)
        //{
        //    if (playerManager.isArmed)
        //    {
        //        weaponSlotManager.HiddenWeaponOnSlot(weapon,false);
        //        playerManager.isArmed = false;
        //    }
        //    else if (!playerManager.isArmed)
        //    {
        //        weaponSlotManager.HiddenWeaponOnSlot(weapon,true);
        //        playerManager.isArmed = true;
        //    }
               
        //}
    }
}
