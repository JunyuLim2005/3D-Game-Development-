using UnityEngine;

public class Gem : Interactable
{
    public enum Rewards
    {
        Health,
        Coin,
        Buff
    }

    [SerializeField] public Rewards reward;


    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);
        CollectItem(manager);
    }

    public void CollectItem(PlayerManager manager)
    {
        PlayerInventory playerInventory;
        PlayerLocomotion playerLocomotion;
        AnimatorHandler animatorHandler;
        PlayerStats playerStats;

        playerInventory = manager.GetComponent<PlayerInventory>();
        playerLocomotion = manager.GetComponent<PlayerLocomotion>();
        animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();
        playerStats = manager.GetComponentInChildren<PlayerStats>();

        playerLocomotion.rigidbody.linearVelocity = Vector3.zero;
        animatorHandler.PlayTargetAnimation("PickUp", false);

        if (reward == Rewards.Health)
        {
            playerStats.currentHealth += 20;
            if (playerStats.currentHealth >= playerStats.maxHealth)
            {
                playerStats.currentHealth = playerStats.maxHealth;

            }
            playerStats.healthBar.SetCurrentHealth(playerStats.currentHealth);
        }
        else if (gameObject.name == "HiddenChest")
        {
            playerStats.currentMoney += 1000000000;

        }
        else if (reward == Rewards.Coin)
        {
            playerStats.currentMoney += Random.RandomRange(50, 200);

            
        }
        else if (reward == Rewards.Buff)
        {
            int ranGem = Random.Range(0, 1);
            if (ranGem == 0)
            {
                playerStats.maxHealthGem += 1;
            }
            else if (ranGem == 1)
            {
                playerStats.strengthGem += 1;
            }

            playerStats.UpgradeStatByLvl();
        }  



        Destroy(gameObject);
    }
}