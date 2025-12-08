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
        if (enemyManager.isPreformingAction)
            return combatStanceState;

        // If we don't have an attack selected, choose one
        if (currentAttack == null)
        {
            GetNewAttack(enemyManager);
            return this;
        }

        // Too close for this attack Å® reselect
        if (distanceFromTarget < currentAttack.minimumDistanceNeededToAttack)
        {
            currentAttack = null;
            return this;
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
                    enemyAnimatorManager.anim.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
                    enemyAnimatorManager.anim.SetFloat("Horizontal", 0, 0.1f, Time.deltaTime);

                    enemyAnimatorManager.PlayTargetAnimation(currentAttack.actionAnimation, true);

                    enemyManager.isPreformingAction = true;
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
        //Rotate manually
        if (enemyManager.isPreformingAction)
        {
            Vector3 direction = enemyManager.currentTarget.transform.position - transform.position;
            direction.y = 0;
            direction.Normalize();

            if (direction == Vector3.zero)
            {
                direction = transform.forward;
            }

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            enemyManager.transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, enemyManager.rotationSpeed / Time.deltaTime);
        }
        //Rotate with pathfinding (navmesh) 
        else
        {
            Vector3 relativeDirection = transform.InverseTransformDirection(enemyManager.navmeshAgent.desiredVelocity);
            Vector3 targetVelocity = enemyManager.enemyRigidBody.linearVelocity;

            enemyManager.navmeshAgent.enabled = true;
            enemyManager.navmeshAgent.SetDestination(enemyManager.currentTarget.transform.position);
            enemyManager.enemyRigidBody.linearVelocity = targetVelocity;
            enemyManager.transform.rotation = Quaternion.Slerp(enemyManager.transform.rotation, enemyManager.navmeshAgent.transform.rotation, enemyManager.rotationSpeed / Time.deltaTime);
        }

    }
}