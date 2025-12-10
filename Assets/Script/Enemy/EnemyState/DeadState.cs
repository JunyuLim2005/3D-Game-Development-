using UnityEngine;

public class DeadState : State
{
    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        // Stop everything
        enemyManager.navmeshAgent.enabled = false;
        enemyManager.enemyRigidBody.isKinematic = true;
        return this;
    }
}
