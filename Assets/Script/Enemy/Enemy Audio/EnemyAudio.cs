using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Attack SFX")]
    public AudioClip lightAttack_01_SFX;
    public AudioClip lightAttack_02_SFX;

    public AudioClip heavyAttack_01_SFX;

    [Header("Movement SFX")]
    public AudioClip footstepWalk_SFX;
    public AudioClip footstepRun_SFX;

    [Header("State SFX")]
    public AudioClip enemyDeath_SFX;
    public AudioClip enemyTakeDmg_SFX;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayLightAttack01()
    {
        audioSource.PlayOneShot(lightAttack_01_SFX);
    }

    public void PlayLightAttack02()
    {
        audioSource.PlayOneShot(lightAttack_02_SFX);
    }

    public void PlayHeavyAttack01()
    {
        audioSource.PlayOneShot(heavyAttack_01_SFX);
    }

    public void PlayFootstep(bool isRunning)
    {
        audioSource.PlayOneShot(isRunning ? footstepRun_SFX : footstepWalk_SFX);
    }

    public void PlayDeathAudio()
    {
        audioSource.PlayOneShot(enemyDeath_SFX);
    }

    public void PlayTakeDmgAudio()
    {
        audioSource.PlayOneShot(enemyTakeDmg_SFX);
    }
}
