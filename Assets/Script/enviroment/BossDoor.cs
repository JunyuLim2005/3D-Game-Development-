using UnityEngine;

public class BossDoor : MonoBehaviour
{
    [Header("门组件")]
    public Animator doorAnimator;       // 门的动画控制器
    public AudioSource doorAudioSource; // 门移动时的沉重音效

    [Header("动画设置")]
    public string openTriggerName = "Open"; // 动画机里的 Trigger 名字

    private bool isOpen = false;

    private void Awake()
    {
        if (doorAnimator == null) doorAnimator = GetComponent<Animator>();
        if (doorAudioSource == null) doorAudioSource = GetComponent<AudioSource>();
    }

    // 这个方法会被拉杆脚本调用
    public void OpenTheDoor()
    {
        if (isOpen) return; // 防止重复打开

        isOpen = true;

        // 1. 播放门的动画
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openTriggerName);
        }

        // 2. 播放门的沉重音效
        if (doorAudioSource != null && doorAudioSource.clip != null)
        {
            doorAudioSource.Play();
        }

        Debug.Log("Boss 房门已开启！");
    }
}