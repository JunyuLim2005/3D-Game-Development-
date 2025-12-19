using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuBGM : MonoBehaviour
{
    public static MainMenuBGM Instance;
    private AudioSource bgmSource;

    private const string VOLUME_KEY = "BGMVolume";
    private const float DEFAULT_VOLUME = 0.5f;

    [SerializeField] private string[] allowBGMScene = { "MainMenu", "SettingMenu" };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        bgmSource = GetComponent<AudioSource>();

        if (bgmSource != null && !bgmSource.isPlaying)
        {
            //save the volume for next
            float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, DEFAULT_VOLUME);
            bgmSource.volume = savedVolume;

            bgmSource.loop = true;
            bgmSource.Play();
        }

        //
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // check this is allow or not
        if (!IsAllowedScene(scene.name))
        {
            // destroy bgm if not in allow list
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
            Destroy(gameObject);
        }
    }

    private bool IsAllowedScene(string sceneName)
    {
        foreach (string allowed in allowBGMScene)
        {
            if (sceneName == allowed)
            {
                return true;
            }
        }
        return false;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public AudioSource GetAudioSource()
    {
        return bgmSource;
    }
}




