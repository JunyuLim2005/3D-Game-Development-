using UnityEngine;

pushusing UnityEngine;

public class CampFire : Interactable
{
    //enum campNo {0, 1, 2, 3};
    [SerializeField] public int campNo = 0;
    public int lvlUpCoin = 1000;

    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);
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
    }
}