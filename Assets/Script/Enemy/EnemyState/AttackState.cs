using UnityEngine;
public class AttackState : State
{
    public CombatStanceState combatStanceState;

    public EnemyAttackAction[] enemyAttack;
    public EnemyAttackAction currentAttack;


    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyStats.isDead) return this;

        Vector3 targetDirection = enemyManager.currentTarget.transform.position - enemyManager.transform.position;
        float distanceFromTarget = Vector3.Distance(enemyManager.currentTarget.transform.position, enemyManager.transform.position);
        float viewableAngle = Vector3.Angle(targetDirection, enemyManager.transform.forward);

        HandleRotateTowardsTarget(enemyManager);

        // Can't attack while performing another action
        if (enemyManager.isPerformingAction)
            return this;

        // If we don't have an attack selected, choose one
        if (currentAttack == null)
        {
            GetNewAttack(enemyManager);

            // no atk, continue chase
            if (currentAttack == null)
                return combatStanceState;

            return this;
        }

        // Too close for this attack Å® reselect
        if (distanceFromTarget < currentAttack.minimumDistanceNeededToAttack)
        {
            currentAttack = null;
            return combatStanceState;
        }

        // Attackable distance
        if (distanceFromTarget <= currentAttack.maximumDistanceNeededToAttack)
        {
            // Check angle
            if (viewableAngle <= currentAttack.maximunAttackAngle &&
                viewableAngle >= currentAttack.minimumAttackAngle)
            {
                if (enemyManager.currentRecoveryTime <= 0)
                {
                    enemyManager.navmeshAgent.isStopped = true;
                    enemyManager.navmeshAgent.ResetPath();

                    //enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
                    //enemyAnimatorManager.anim.SetFloat("Horizontal", 0, 0.1f, Time.deltaTime);

                    enemyAnimatorManager.PlayTargetAnimation(currentAttack.actionAnimation, true);

                    enemyManager.isPerformingAction = true;
                    enemyManager.currentRecoveryTime = currentAttack.recoveryTime;

                    currentAttack = null;
                    return combatStanceState;
                }
            }
        }

        return combatStanceState;
    }

    private void GetNewAttack(EnemyManager enemyManager)
    {
        Vector3 targetDirection =  enemyManager.currentTarget.transform.position - enemyManager.transform.position;
        float viewableAngle = Vector3.Angle(targetDirection, enemyManager.transform.forward);
        float distanceFromTarget = Vector3.Distance(enemyManager.currentTarget.transform.position, enemyManager.transform.position);
        int maxScore = 0;

        // First pass: calculate total score
        foreach (EnemyAttackAction attack in enemyAttack)
        {
            if (IsValidAttack(distanceFromTarget, viewableAngle, attack))
                maxScore += attack.attackScore;
        }

        if (maxScore == 0) return;

        int randomValue = Random.Range(0, maxScore);
        int tempScore = 0;

        // Second pass: choose attack by weighted score
        foreach (EnemyAttackAction attack in enemyAttack)
        {
            if (IsValidAttack(distanceFromTarget, viewableAngle, attack))
            {
                tempScore += attack.attackScore;
                if (tempScore > randomValue)
                {
                    currentAttack = attack;
                    return;
                }
            }
        }
    }

    private bool IsValidAttack(float distance, float angle, EnemyAttackAction attack)
    {
        return distance <= attack.maximumDistanceNeededToAttack &&
               distance >= attack.minimumDistanceNeededToAttack &&
               angle <= attack.maximunAttackAngle &&
               angle >= attack.minimumAttackAngle;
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