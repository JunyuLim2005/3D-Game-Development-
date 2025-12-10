using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    private AudioSource bgmAudio;
    private Slider volumeSilder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(volumeSilder != null)
        {
            volumeSilder = GetComponent<Slider>();
        }

        if(bgmAudio != null && volumeSilder != null)
        {
            volumeSilder.value = bgmAudio.volume;
            volumeSilder.onValueChanged.AddListener(onVolumeChanged);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onVolumeChanged(float value)
    {
        if(bgmAudio != null )
        {
            bgmAudio.volume = value;
        }
    }
}
