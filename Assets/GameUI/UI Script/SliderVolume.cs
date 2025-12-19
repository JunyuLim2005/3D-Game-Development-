using UnityEngine;
using UnityEngine.UI;

public class SliderVolume : MonoBehaviour
{
    private Slider volumeSlider;
    private const string VOLUME_KEY = "BGMVolume";
    private const float DEFAULT_VOLUME = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       volumeSlider = GetComponent<Slider>();

        if(volumeSlider != null )
        {
            if(MainMenuBGM.Instance != null )
            {
                float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, DEFAULT_VOLUME);
                volumeSlider.value = savedVolume;

                ApplyVolume(savedVolume);

                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
                AudioSource bgmSource = MainMenuBGM.Instance.GetAudioSource();
               
            }
        }
    }

    private void OnVolumeChanged(float value)
    {
        ApplyVolume(value);

        PlayerPrefs.SetFloat(VOLUME_KEY, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float volume)
    {
        if (MainMenuBGM.Instance != null)
        {
            AudioSource bgmSource = MainMenuBGM.Instance.GetAudioSource();
            if (bgmSource != null)
            {
                bgmSource.volume = volume;
            }
        }
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        }
    }

}
