using UnityEngine;
using UnityEngine.UI;

public class SliderVolume : MonoBehaviour
{
    private Slider volumeSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       volumeSlider = GetComponent<Slider>();

        if(volumeSlider != null )
        {
            if(MainMenuBGM.Instance != null )
            {
                AudioSource bgmSource = MainMenuBGM.Instance.GetAudioSource();
                if( bgmSource != null )
                {
                    volumeSlider.value = bgmSource.volume;
                }
            }

            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
    }

    private void OnVolumeChanged(float value)
    {
        if (MainMenuBGM.Instance != null)
        {
            AudioSource bgmSource = MainMenuBGM.Instance.GetAudioSource();
            if (bgmSource != null)
            {
                bgmSource.volume = value;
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
