using UnityEngine;

public class AttackState : State
{
    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        //Select one of our many attack based on attack scores
        //if the selected attack is not able to be used because of bad angle or distance, select a new attack
        //set our recovery timer to the attacks recovery time
        //return the combat stance state
        return this;
    }
}
