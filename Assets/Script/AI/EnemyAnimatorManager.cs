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
        if (anim.applyRootMotion)
        {
            Vector3 velocity = anim.deltaPosition / Time.deltaTime;
            enemyManager.enemyRigidBody.linearVelocity = velocity;
        }
    }


}
