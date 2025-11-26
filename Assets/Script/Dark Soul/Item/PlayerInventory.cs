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
    }

    public void HandleWeapon()
    {
        if (inputHandler.weaponFlag)
        {
            if (playerManager.isArmed)
            {

                weaponSlotManager.UnLoadWeaponOnSlot(weapon);
                playerManager.isArmed = false;
            }
            else if (!playerManager.isArmed)
            {
                weaponSlotManager.LoadWeaponOnSlot(weapon);
                playerManager.isArmed = true;
            }
               
        }
    }
}
