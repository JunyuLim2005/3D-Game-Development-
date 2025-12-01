using UnityEngine;

public class IdleState : State
{
    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        //look for a pontential target
        //Swtich to the pursue target state if target is found
        //if  not return this state
        return this;
    }
}
