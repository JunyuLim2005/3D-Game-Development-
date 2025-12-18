using UnityEngine;
using TMPro;
using System.Collections;

public class WeaponDoor : Interactable
{
    [Header("Artifact Name Settings")]
    public string artifactName1 = "Crown";
    public string artifactName2 = "Necklace";
    public string artifactName3 = "Ring";

    [Header("UI Configuration")]
    public TMP_Text doorHintText;      // 引用你的 Canvas 提示文字
    public float displayTime = 2f;    // 提示显示时长

    [Header("Components")]
    public Animator doorAnimator;
    public string openTrigger = "Open";
    public AudioSource doorAudioSource;
    public AudioClip openSound;       // 成功声音
    public AudioClip lockedSound;     // 失败声音

    [Header("Status")]
    public bool isOpened = false;

    private Coroutine hideHintCoroutine; // 用于控制 UI 自动消失的协程

    private void Start()
    {
        // 初始时确保提示文字是关闭的
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
    }

    public override void Interact(PlayerManager manager)
    {
        if (isOpened) return;

        PlayerInventory inventory = manager.GetComponentInChildren<PlayerInventory>();

        if (inventory == null)
        {
            return;
        }

        // 检查神器
        bool hasA = inventory.CheckItemName(artifactName1);
        bool hasB = inventory.CheckItemName(artifactName2);
        bool hasC = inventory.CheckItemName(artifactName3);


        if (hasA && hasB && hasC)
        {
            OpenTheDoor(manager);
        }
        else
        {
            ShowHint("You do not possess enough item.");
            PlaySound(lockedSound);
        }
    }

    // 显示 UI 提示并处理协程
    private void ShowHint(string message)
    {
        if (doorHintText != null)
        {
         
            doorHintText.text = message;
            doorHintText.gameObject.SetActive(true);

            // 如果之前已经在倒计时隐藏，先停止它
            if (hideHintCoroutine != null)
                StopCoroutine(hideHintCoroutine);

            // 开启新倒计时
            hideHintCoroutine = StartCoroutine(HideHintAfterSeconds(displayTime));
        }
        
    }

    private void OpenTheDoor(PlayerManager manager)
    {
        isOpened = true;

        // 开门前确保提示立刻消失
        if (hideHintCoroutine != null)
            StopCoroutine(hideHintCoroutine);

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);

        // 播放动作与动画
        if (doorAnimator != null)
            doorAnimator.SetTrigger(openTrigger);

        PlaySound(openSound); // 播放成功开门声音

        gameObject.tag = "Untagged"; //
    }

    // 播放音效的方法
    private void PlaySound(AudioClip clip)
    {
        if (doorAudioSource != null && clip != null)
        {
            doorAudioSource.PlayOneShot(clip);
        }
    }

    // 协程：等待指定时间后隐藏 UI
    private IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
        hideHintCoroutine = null;
    }
}