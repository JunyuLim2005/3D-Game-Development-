using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Player Audio Clip")]
    public AudioClip lightAttack_01_SFX;
    public AudioClip lightAttack_02_SFX;

    public AudioClip HeavyAttack_01_SFX;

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
        audioSource.PlayOneShot(HeavyAttack_01_SFX);
    }
}
