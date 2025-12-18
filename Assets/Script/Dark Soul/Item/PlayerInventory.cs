using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    PlayerManager playerManager;
    InputHandler inputHandler;
    WeaponSlotManager weaponSlotManager;

    public WeaponItem weapon;

    public List<WeaponItem> weaponsInventory;
   
    private void Awake()
    {
        weaponSlotManager = GetComponentInChildren<WeaponSlotManager>();
        playerManager = GetComponentInChildren<PlayerManager>();
        inputHandler = GetComponentInChildren<InputHandler>();
        

    }

    private void Start()
    {
        weaponSlotManager.LoadWeaponOnSlot(weapon);
    }

    //Hide Weapon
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
