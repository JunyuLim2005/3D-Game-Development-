using UnityEngine;
using UnityEngine.UI;

//slider control the game bgm
public class BGMVolumeControl : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioSource bgmSource;

    void Start()
    { 
        volumeSlider.value = bgmSource.volume;

        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    void SetVolume(float value)
    {
        bgmSource.volume = value;
    }
}