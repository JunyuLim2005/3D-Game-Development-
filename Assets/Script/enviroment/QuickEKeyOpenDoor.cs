using UnityEngine;

public class TriggerAreaOpenDoor : MonoBehaviour
{
    [Header("核心配置")]
    public Animator doorAnim; // 拖拽门的Animator组件
    public string openTriggerName = "EldenOpen"; // 开门动画Trigger名称
    public string playerTag = "Player"; // 玩家标签（默认Player）

    [Header("音效配置")] // ✨ 新增：音效部分
    public AudioSource doorAudioSource; // 拖拽 AudioSource 组件
    public AudioClip openSound;         // 拖拽 开门的声音文件

    public bool isPlayerInTrigger; // 玩家是否在检测区域内
    public bool isDoorOpened; // 门是否已打开

    private void Awake()
    {
        // 自动获取Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();

        // ✨ 新增：自动获取 AudioSource 组件
        if (doorAudioSource == null)
            doorAudioSource = GetComponent<AudioSource>();

        // 初始化状态
        isPlayerInTrigger = false;
        isDoorOpened = false;
    }

    // 玩家进入检测区域（Box Collider触发）
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
        // 仅响应玩家根物体（避免武器/子物体误触发）
        GameObject playerRoot = other.transform.root.gameObject;
        Debug.Log(playerRoot);
        if (playerRoot.CompareTag(playerTag))
        {
            Debug.Log("isTrigger");
            isPlayerInTrigger = true;
        }
    }

    // 玩家离开检测区域
    private void OnTriggerExit(Collider other)
    {
        GameObject playerRoot = other.transform.root.gameObject;
        if (playerRoot.CompareTag(playerTag))
        {
            isPlayerInTrigger = false;
        }
    }

    private void Update()
    {
        // 核心逻辑：检测区域内 + 门未开 + 按F键 → 开门
        if (isPlayerInTrigger && !isDoorOpened && Input.GetKeyDown(KeyCode.F))
        {
            OpenDoor();
        }
    }

    // 播放开门动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 锁定，避免重复触发

        // 播放开门动画
        if (doorAnim != null)
        {
            doorAnim.SetTrigger(openTriggerName);
        }

        // ✨ 新增：播放开门音效
        PlayOpenSound();

        // 可选：禁用门的物理碰撞体（开门后不阻挡）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null && !doorCollider.isTrigger)
            doorCollider.enabled = false;
    }

    // ✨ 新增：独立的播放声音方法
    private void PlayOpenSound()
    {
        if (doorAudioSource != null && openSound != null)
        {
            doorAudioSource.PlayOneShot(openSound);
        }
        else
        {
            Debug.LogWarning("⚠️ 缺少 AudioSource 或 AudioClip，无法播放开门声！");
        }
    }
}