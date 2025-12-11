using UnityEngine;

public class IdleState : State
{
    public PursueTargetState pursueTargetState;

    public LayerMask detectionLayer;

    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyStats.isDead) return this;

        //look for a pontential target
        //Swtich to the pursue target state if target is found
        //if not return this state

        #region Handle Enemy Target Detection

        Collider[] colliders = Physics.OverlapSphere(transform.position, enemyManager.detectionRadius, detectionLayer);

        for (int i = 0; i < colliders.Length; i++)
        {
            CharacterStats characterStats = colliders[i].transform.GetComponent<CharacterStats>();

            if (characterStats != null)
            {
                //Check for team ID
                Vector3 targetDirection = characterStats.transform.position - transform.position;
                float viewableAngle = Vector3.Angle(targetDirection, transform.forward);

                if (viewableAngle > enemyManager.minimumDetectionAngle && viewableAngle < enemyManager.maximumDetectionAngle)
                {
                    RaycastHit hit;
                    Vector3 rayOrigin = enemyManager.transform.position + Vector3.up * 1.5f;

                    if (Physics.Raycast(rayOrigin, targetDirection.normalized, out hit, enemyManager.detectionRadius, detectionLayer))
                    {
                        //if hit is not player(ingoneRaycast - wall)
                        if (!hit.transform.CompareTag("Player"))
                            return this;  //back to IDLE state, not chase
                    }

                    //chase player
                    enemyManager.currentTarget = characterStats;

                }
            }
        }
        #endregion

        #region Handle Switching to Next State
        if (enemyManager.currentTarget != null)
        {
            return pursueTargetState;
        }
        else
        {
            return this;
        }
        #endregion
    }
}