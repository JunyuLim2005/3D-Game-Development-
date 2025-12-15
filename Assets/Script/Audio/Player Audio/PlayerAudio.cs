using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Attack SFX")]
    public AudioClip lightAttack_01_SFX;
    public AudioClip lightAttack_02_SFX;

    public AudioClip heavyAttack_01_SFX;

    [Header("Movement SFX")]
    public AudioClip[] footstepWalk_SFX;
    public AudioClip[] footstepRun_SFX;
    public AudioClip playerDash_SFX;

    [Header("State SFX")]
    public AudioClip playerDeath_SFX;
    public AudioClip playerTakeDmg_SFX;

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

    public void PlayDashAudio()
    {
        audioSource.PlayOneShot(playerDash_SFX);
    }

    public void PlayLeftFootstep(bool isSprinting)
    {
        //check play is walk or run
        AudioClip[] clips = isSprinting ? footstepRun_SFX : footstepWalk_SFX;

        if (clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];

        audioSource.PlayOneShot(clip);

    }
    public void PlayRightFootstep(bool isSprinting)
    {
        //check play is walk or run
        AudioClip[] clips = isSprinting ? footstepRun_SFX : footstepWalk_SFX;

        if (clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];

        audioSource.PlayOneShot(clip);
    }

    public void PlayDeathAudio()
    {
        audioSource.PlayOneShot(playerDeath_SFX);
    }

    public void PlayTakeDmgAudio()
    {
        audioSource.PlayOneShot(playerTakeDmg_SFX);
    }
}
