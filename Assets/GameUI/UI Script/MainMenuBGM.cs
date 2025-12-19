using Unity.VisualScripting;
using UnityEngine;

public class MainMenuBGM : MonoBehaviour
{
    public static MainMenuBGM Instance;
    private AudioSource bgmSource;

    private const string VOLUME_KEY = "BGMVolume";
    private const float DEFAULT_VOLUME = 0.5f;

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

        if(bgmSource != null && !bgmSource.isPlaying)
        {
            //save the volume for next
            float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, DEFAULT_VOLUME);
            bgmSource.volume = savedVolume;
             
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }
   
    public AudioSource GetAudioSource()
    {
        return bgmSource;
    }
}
