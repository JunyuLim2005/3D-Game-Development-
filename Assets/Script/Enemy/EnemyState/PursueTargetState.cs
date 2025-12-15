using UnityEngine;

public class PursueTargetState : State
{
    public CombatStanceState combatStanceState;

    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyStats.isDead) return this;
        
        float distanceFromTarget = Vector3.Distance(enemyManager.currentTarget.transform.position, enemyManager.transform.position);

        //if action, stop moving
        if (enemyManager.isPerformingAction)
        {
            enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
            return this;
        }

        if (!enemyManager.navmeshAgent.hasPath || enemyManager.navmeshAgent.destination != enemyManager.currentTarget.transform.position)
        {
            enemyManager.navmeshAgent.SetDestination(enemyManager.currentTarget.transform.position);
        }

        //if not action, moving
        if (!enemyManager.isPerformingAction)
        {
            enemyManager.navmeshAgent.isStopped = false;

            enemyManager.navmeshAgent.SetDestination(enemyManager.currentTarget.transform.position);

            float speedPercent = enemyManager.movementSpeed / enemyManager.navmeshAgent.speed;

            enemyAnimatorManager.anim.SetFloat("Vertical", speedPercent, 0.1f, Time.deltaTime);
        }

        HandleRotateTowardsTarget(enemyManager);

        if (distanceFromTarget <= enemyManager.maximumAttackRange)
            return combatStanceState;

        return this;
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
