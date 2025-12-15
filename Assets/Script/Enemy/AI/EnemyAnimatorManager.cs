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

        // move
        enemyManager.transform.position = targetPos;

        // synco navmesh position
        enemyManager.navmeshAgent.nextPosition = targetPos;

        // rotate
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
        enemyManager.isInteracting = false;

        // synco NavMeshAgent to Transform
        enemyManager.navmeshAgent.Warp(enemyManager.transform.position);

        enemyManager.navmeshAgent.isStopped = false;
        enemyManager.navmeshAgent.ResetPath();
    }
}
