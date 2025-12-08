using UnityEngine;

public class PursueTargetState : State
{
    public CombatStanceState combatStanceState;

    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyStats.isDead) return this;

        float distanceFromTarget = Vector3.Distance(enemyManager.currentTarget.transform.position, enemyManager.transform.position);

        if (enemyManager.isPreformingAction)
        {
            enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
            return this;
        }

        // Move animation
        enemyAnimatorManager.anim.SetFloat("Vertical", 1, 0.1f, Time.deltaTime);

        // Move only when not attacking
        enemyManager.navmeshAgent.SetDestination(enemyManager.currentTarget.transform.position);

        HandleRotateTowardsTarget(enemyManager);

        if (distanceFromTarget <= enemyManager.maximumAttackRange)
            return combatStanceState;

        return this;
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
