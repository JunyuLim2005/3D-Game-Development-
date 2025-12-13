using UnityEngine;

public class EnemyAnimatorHandler : MonoBehaviour
{
    public Animator anim;
    EnemyAudio enemyAudio;
    EnemyManager enemyManager;

    public void Awake()
    {

        anim = GetComponent<Animator>();
        enemyAudio = GetComponent<EnemyAudio>();
        enemyManager = GetComponent<EnemyManager>();

    }

    public void PlayEnemyFootstep()
    {

    }

    public void PlayEnemyAttack()
    {

    }

    public void PlayEnemyHit()
    {

    }
}
