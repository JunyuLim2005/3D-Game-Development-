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

    private void HandleRotateTowardsTarget(EnemyManager enemyManager)
    {
        if (enemyManager.isPreformingAction)
        {
            Vector3 direaction = enemyManager.currentTarget.transform.position - enemyManager.transform.position;
            direaction.y = 0;

            if (direaction.sqrMagnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(direaction);
                enemyManager.transform.rotation = Quaternion.Slerp(enemyManager.transform.rotation, targetRot, enemyManager.rotationSpeed * Time.deltaTime
                );
            }
            return;
        }

        Vector3 agentDir = enemyManager.navmeshAgent.desiredVelocity;
        agentDir.y = 0;

        if (agentDir.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(agentDir);
            enemyManager.transform.rotation = Quaternion.Slerp(enemyManager.transform.rotation, targetRot, enemyManager.rotationSpeed * Time.deltaTime
            );
        }
    }
}
