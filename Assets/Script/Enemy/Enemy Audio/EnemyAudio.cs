using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Attack SFX")]
    public AudioClip lightAttack_01_SFX;
    public AudioClip lightAttack_02_SFX;
    public AudioClip lightAttack_03_SFX;


    [Header("Movement SFX")]
    public AudioClip footstepWalk_SFX;
    public AudioClip footstepRun_SFX;

    [Header("State SFX")]
    public AudioClip enemyDeath_SFX;
    public AudioClip enemyTakeDmg_SFX;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 1f;   // 3D sound
        audioSource.playOnAwake = false;
    }

    #region Attack Sound
    public void PlayLightAttack01()
    {
        audioSource.PlayOneShot(lightAttack_01_SFX);
    }

    public void PlayLightAttack02()
    {
        audioSource.PlayOneShot(lightAttack_02_SFX);
    }

    public void PlayLightAttack03()
    {
        audioSource.PlayOneShot(lightAttack_03_SFX);
    }
    #endregion

    #region Movement Sound
    public void PlayFootstepWalk()
    {
        audioSource.PlayOneShot(footstepWalk_SFX);
    }

    public void PlayFootstepRun()
    {
        audioSource.PlayOneShot(footstepRun_SFX);
    }
    #endregion


    #region States Sound
    public void PlayDeathAudio()
    {
        audioSource.PlayOneShot(enemyDeath_SFX);
    }

    public void PlayTakeDmgAudio()
    {
        audioSource.PlayOneShot(enemyTakeDmg_SFX);
    }

    #endregion
}
