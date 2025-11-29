using UnityEngine;

public class EnemyAnimatorManager : AnimatorManager
{
    EnemyLocomotionManager enemyLocomotionManager;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyLocomotionManager = GetComponent<EnemyLocomotionManager>();
    }

    private void OnAimatorMove()
    {
        float delta = Time.deltaTime;
        enemyLocomotionManager.enemyRigidBody.linearDamping = 0;
        Vector3 deltaPosition = anim.deltaPosition;
        deltaPosition.y = 0;
        Vector3 velocity = deltaPosition / delta;
        enemyLocomotionManager.enemyRigidBody.linearVelocity = velocity;
    }
}
