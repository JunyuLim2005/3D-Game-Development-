using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    AnimatorHandler animatorHandler;
    InputHandler inputHandler;
    PlayerStats playerStats;
    public string lastAttack;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        inputHandler = GetComponent<InputHandler>();
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
    }

    public void HandleWeaponCombo(WeaponItem weapon)
    {
        if (inputHandler.comboFlag)
        {
            playerStats.calCurrentDmg(playerStats.strength * 1.5);
            animatorHandler.anim.SetBool("canDoCombo", false);
            if (lastAttack == weapon.light_Attack_1)
            {
                animatorHandler.PlayTargetAnimation(weapon.light_Attack_2, true);
            }
        }
    }

    public void HandleLightAttack(WeaponItem weapon)
    {
        playerStats.calCurrentDmg(playerStats.strength * 1);
        animatorHandler.PlayTargetAnimation(weapon.light_Attack_1, true);
        lastAttack = weapon.light_Attack_1;
    }


    public void HandleHeavyAttack(WeaponItem weapon)
    {
        playerStats.calCurrentDmg(playerStats.strength * 2);
        animatorHandler.PlayTargetAnimation(weapon.heavy_Attack_1, true);
        lastAttack= weapon.heavy_Attack_1;
    }
}
