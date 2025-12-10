using UnityEngine;

public class Gem : Interactable
{
    public enum Rewards
    {
        Buff,
        Coin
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
        animatorHandler.PlayTargetAnimation("PickUp", true);

        if (reward == Rewards.Buff)
        {
            playerStats.currentHealth += 20;
            if (playerStats.currentHealth >= playerStats.maxHealth)
            {
                playerStats.currentHealth = playerStats.maxHealth;

            }
            playerStats.healthBar.SetCurrentHealth(playerStats.currentHealth);
        }
        else if (reward == Rewards.Coin)
        {
            playerStats.currentMoney += Random.RandomRange(100, 200);
        }

        Destroy(gameObject);
    }
}
