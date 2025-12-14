using UnityEngine;

public class EnemyAnimatorManager : AnimatorManager
{
    EnemyManager enemyManager;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        enemyManager = GetComponentInParent<EnemyManager>();
    }

    /*
    private void OnAnimatorMove()
    {
        float delta = Time.deltaTime;
        enemyManager.enemyRigidBody.linearDamping = 0;
        Vector3 deltaPosition = anim.deltaPosition;
        deltaPosition.y = 0;
        Vector3 velocity = deltaPosition / delta;
        enemyManager.enemyRigidBody.linearVelocity = velocity;
    }
    */

    public void OnAnimatorMove()
    {
        if (!enemyManager.isInteracting) return;

        Vector3 delta = anim.deltaPosition;
        delta.y = 0;

        Vector3 targetPos = enemyManager.transform.position + delta;

        // check player
        if (Physics.CapsuleCast(enemyManager.transform.position + Vector3.up * 0.5f, enemyManager.transform.position + Vector3.up * 1.5f,
            0.4f, delta.normalized, delta.magnitude, LayerMask.GetMask("Player", "Obstacles")))
        {
            // be blocked, stop movement
            return;
        }

        // move
        enemyManager.transform.position = targetPos;

        // synco navmesh positionÅj
        enemyManager.navmeshAgent.nextPosition = targetPos;

        enemyManager.transform.rotation *= anim.deltaRotation;
    }

    public void EnableRootMotion()
    {
        enemyManager.isInteracting = true;
    }

    public void DisableRootMotion()
    {
        enemyManager.isInteracting = false;
    }

    //recovery status
    public void EndAttack()
    {
        enemyManager.isPerformingAction = false;
        enemyManager.navmeshAgent.isStopped = false;
        enemyManager.navmeshAgent.ResetPath();
    }
}
