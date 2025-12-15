using Unity.VisualScripting;
using UnityEngine;

public class MainMenuBGM : MonoBehaviour
{
    public static MainMenuBGM Instance;
    private AudioSource bgmSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
        bgmSource = GetComponent<AudioSource>();

        if(!bgmSource.isPlaying)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }
   
    public AudioSource GetAudioSource()
    {
        return bgmSource;
    }
}
