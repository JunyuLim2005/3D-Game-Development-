using UnityEngine;

public class EnemyAnimatorHandler : MonoBehaviour
{
    public Animator anim;
    EnemyAudio enemyAudio;
    EnemyManager enemyManager;

    public void Awake()
    {

        anim = GetComponent<Animator>();
        enemyAudio = GetComponentInParent<EnemyAudio>();

    }


    #region Movement Sound
    public void PlayEnemyFootstepWalk()
    {
        enemyAudio.PlayFootstepWalk();

    }

    public void PlayEnemyFootstepRun()
    {
        enemyAudio.PlayFootstepRun();

    }

    #endregion


    #region Attack Sound

    public void PlayEnemyLightAttack01()
    {
        enemyAudio.PlayLightAttack01();
    }

    public void PlayEnemyLightAttack02()
    {
        enemyAudio.PlayLightAttack02();
    }
    public void PlayEnemyLightAttack03()
    {
        enemyAudio.PlayLightAttack03();
    }

    #endregion


    #region Status Sound
    public void PlayEnemyDeath()
    {
        enemyAudio.PlayDeathAudio();
    }

    public void PlayEnemyTakeDmg()
    {
        enemyAudio.PlayTakeDmgAudio();
    }

    #endregion
}
