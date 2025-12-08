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

        if (enemyManager.isPreformingAction)
        {
            enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
        }

        if(enemyManager.currentRecoveryTime <= 0 && distanceFromTarget <= enemyManager.maximumAttackRange)
        {
            return attackState;
        }
        else if(distanceFromTarget > enemyManager.maximumAttackRange)
        {
            return pursueTargetState;
        }
        else
        {
            return this;
        }
        
    }
    private void HandleRotateTowardsTarget(EnemyManager enemy)
    {
        if (enemy.isPreformingAction)
        {
            Vector3 dir = enemy.currentTarget.transform.position - enemy.transform.position;
            dir.y = 0;

            if (dir.sqrMagnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                enemy.transform.rotation = Quaternion.Slerp(
                    enemy.transform.rotation,
                    targetRot,
                    enemy.rotationSpeed * Time.deltaTime
                );
            }
            return;
        }

        Vector3 agentDir = enemy.navmeshAgent.desiredVelocity;
        agentDir.y = 0;

        if (agentDir.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(agentDir);
            enemy.transform.rotation = Quaternion.Slerp(
                enemy.transform.rotation,
                targetRot,
                enemy.rotationSpeed * Time.deltaTime
            );
        }
    }
}
