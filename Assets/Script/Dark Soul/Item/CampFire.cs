using UnityEngine;


public class CampFire : Interactable
{
    //enum campNo {0, 1, 2, 3};
    [SerializeField] public int campNo = 0;
    public int lvlUpCoin = 1000;

    public string GetLevelUpPrompt(PlayerStats stats)
    {
        if(stats.currentMoney >= lvlUpCoin)
        {
            return "[F] Level Up( Cost: " + lvlUpCoin + " Coins)";
        }
        else
        {
            return "Not enough coins( Need: " + lvlUpCoin + ", Current: " + stats.currentMoney + ")";
        }
    }

    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);
        if(manager.playerStats.currentMoney >= lvlUpCoin)
        {
            LvlUp(manager);
            Debug.Log("Level Up");
        }
        else
        {
            Debug.Log("Not enough money");
        }
        
        ActiveCampFire(manager);

    }

    public void ActiveCampFire(PlayerManager manager)
    {
        PlayerInventory playerInventory;
        PlayerLocomotion playerLocomotion;
        AnimatorHandler animatorHandler;

        playerInventory = manager.GetComponent<PlayerInventory>();
        playerLocomotion = manager.GetComponent<PlayerLocomotion>();
        animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();

        playerLocomotion.rigidbody.linearVelocity = Vector3.zero;
        animatorHandler.PlayTargetAnimation("PickUp", true);


        if (GameObject.FindGameObjectWithTag("CampFire") != null)
        {
            GameObject.FindGameObjectWithTag("CampFire").tag = "Interactable";
        }

        //Display CampFire UI -Display Coin needed to lvl up -Display LvlUp button

        gameObject.tag = "CampFire";

    }

    public void LvlUpButton(PlayerManager manager)
    {
        if (manager.playerStats.currentMoney >= lvlUpCoin)
        {
            LvlUp(manager);
            //Display Text: LvlUp Success
        }
        else
        {
            //Display Text: Not Enough Coin to lvlUp
        }
    }


    public void LvlUp(PlayerManager manager)
    {
        manager.playerStats.LvlUpUpdate(lvlUpCoin);
        lvlUpCoin = (int)(lvlUpCoin * 1.1);

        PlayerLevelPopUp popUp = manager.GetComponent<PlayerLevelPopUp>();
        if (popUp != null)
        {
            popUp.ShowLevelUp();
        }
    }
}