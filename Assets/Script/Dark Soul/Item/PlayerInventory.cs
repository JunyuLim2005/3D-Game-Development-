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
    
    public bool CheckItemName(string checkName)
    {
        bool isTrue = false;
        if(weaponsInventory.Count != 0)
        {
            for (int i = 0; i < weaponsInventory.Count; i++)
            {
                string name = weaponsInventory[i].itemName;
                if (checkName == name)
                {
                    isTrue = true;
                    Debug.Log(checkName + ": true");
                }
            }
        }
        
        return isTrue;
    }

  
}
