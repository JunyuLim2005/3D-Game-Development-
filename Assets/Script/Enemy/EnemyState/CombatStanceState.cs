using UnityEngine;

public class CombatStanceState : State
{
    public AttackState attackState;
    public PursueTargetState pursueTargetState;

    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyStats.isDead) return this;

        //if in attack range return attack State
        //if we are in a cool down after attacking, return this state and continue circling player
        //if the player runs out of range return the pursuetarget state

        float distanceFromTarget = Vector3.Distance(enemyManager.currentTarget.transform.position, enemyManager.transform.position);
        //potemtially circle player  or walk around them

        HandleRotateTowardsTarget(enemyManager);

        //when performing - stand
        if (enemyManager.isPerformingAction)
        {
            enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
            return this;

        }

        if (distanceFromTarget > enemyManager.maximumAttackRange)
        {
            return pursueTargetState;
        }

        if (enemyManager.currentRecoveryTime > 0)
        {
            return pursueTargetState;
        }

       
        return attackState;


    }
    private void HandleRotateTowardsTarget(EnemyManager enemyManager)
    {
        if (enemyManager.isInteracting)
            return;

        Vector3 direaction = enemyManager.currentTarget.transform.position - enemyManager.transform.position;
        direaction.y = 0;

        if (direaction.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(direaction);
            enemyManager.transform.rotation = Quaternion.Slerp(enemyManager.transform.rotation, rot, enemyManager.rotationSpeed * Time.deltaTime);
        }
    }
}
