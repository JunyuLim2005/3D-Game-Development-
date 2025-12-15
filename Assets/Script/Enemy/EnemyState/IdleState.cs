using UnityEngine;

public class IdleState : State
{
    public PursueTargetState pursueTargetState;

    public LayerMask detectionLayer; //player
    public LayerMask obstacleLayer; //wall

    public override State Tick(EnemyManager enemyManager, EnemyStats enemyStats, EnemyAnimatorManager enemyAnimatorManager)
    {
        if (enemyManager.currentTarget != null)
        {
            if (enemyManager.currentTarget.isDead)
            {
                enemyManager.currentTarget = null;
            }
        }

        if (enemyStats.isDead) return this;

        //look for a pontential target
        //Swtich to the pursue target state if target is found
        //if not return this state

        #region Handle Enemy Target Detection

        Collider[] colliders = Physics.OverlapSphere(enemyManager.transform.position, enemyManager.detectionRadius, detectionLayer);

        for (int i = 0; i < colliders.Length; i++)
        {
            CharacterStats characterStats =
                colliders[i].GetComponent<CharacterStats>();

            if (characterStats == null)
                continue;

            Vector3 targetDir =
                characterStats.transform.position - enemyManager.transform.position;
            targetDir.y = 0;

            float viewableAngle =
                Vector3.Angle(enemyManager.transform.forward, targetDir);

            if (viewableAngle < enemyManager.minimumDetectionAngle ||
                viewableAngle > enemyManager.maximumDetectionAngle)
                continue;

            // Raycast check wall
            Vector3 rayOrigin = enemyManager.transform.position + Vector3.up;
            Vector3 targetPoint = characterStats.transform.position + Vector3.up;

            if (Physics.Linecast(rayOrigin, targetPoint, obstacleLayer))
            {
                Debug.DrawLine(rayOrigin, targetPoint, Color.red);
                continue;
            }

            //if not wall, pursue target
            enemyManager.currentTarget = characterStats;
            return pursueTargetState;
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