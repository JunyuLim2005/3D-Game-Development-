using UnityEngine;
using TMPro;
using System.Collections;

public class EldenRingStyleDoor : MonoBehaviour
{
    // 门的可开侧（法环风格：仅外侧/仅内侧）
    public enum DoorValidSide
    {
        Out,  // 只能从外侧开（比如地牢正门）
        In    // 只能从内侧开（比如捷径门）
    }

    [Header("核心配置")]
    public DoorValidSide doorValidSide; // 选择门能打开的侧
    public Animator doorAnim;          // 门的Animator组件
    public string openTriggerName = "EldenOpen"; // 开门动画Trigger
    public string playerTag = "Player"; // 玩家标签（默认Player）

    [Header("音效配置")] // ✨ 新增：音效部分
    public AudioSource doorAudioSource; // 拖拽 AudioSource 组件
    public AudioClip openSound;         // 开门成功的声音 (沉重摩擦)
    public AudioClip lockedSound;       // 开门失败的声音 (锁住的哐当声)

    [Header("UI 提示")]
    public TMP_Text doorHintText;   // Canvas里的提示文字

    private bool isPlayerInValidSide;   // 玩家是否在「可开门侧」的触发区
    private bool isPlayerInOutSide;     // 玩家是否在「Out」侧的触发区
    private bool isDoorOpened;          // 门是否已打开
    Collider doorCollider;
    GameObject doorTag;

    private Coroutine hideHintCoroutine;

    private void Awake()
    {
        doorTag = this.gameObject;
        doorCollider = GetComponent<Collider>();

        // 自动获取组件
        if (doorAnim == null) doorAnim = GetComponent<Animator>();

        // ✨ 新增：自动获取 AudioSource
        if (doorAudioSource == null) doorAudioSource = GetComponent<AudioSource>();

        isPlayerInValidSide = false;
        isDoorOpened = false;
        isPlayerInOutSide = false;

        // 恢复 UI 初始化
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
    }

    // 玩家进入触发区 → 判定是否在可开门侧
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        // ⚠️ 注意：这里的逻辑取决于您如何设置 Trigger 的 Tag
        // 假设您的触发器物体上挂了这个脚本，并且物体本身有 "Out" 或 "In" 的 Tag
        bool enteredOutSide = doorTag.CompareTag("Out");
        bool enteredInSide = doorTag.CompareTag("In");

        // 判定是否在可开门侧
        isPlayerInValidSide = (enteredOutSide && doorValidSide == DoorValidSide.Out) ||
                              (enteredInSide && doorValidSide == DoorValidSide.In);

        // 记录是否在 Out 侧 (用于决定是否显示提示)
        isPlayerInOutSide = enteredOutSide;
    }

    // 玩家离开触发区 → 重置状态，并隐藏提示
    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag(playerTag))
        {
            isPlayerInValidSide = false;
            isPlayerInOutSide = false;

            // 停止协程并隐藏文本
            if (hideHintCoroutine != null)
                StopCoroutine(hideHintCoroutine);

            if (doorHintText != null)
                doorHintText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // 核心逻辑：检测按键 F + 门未开
        if (Input.GetKeyDown(KeyCode.F) && !isDoorOpened)
        {
            if (isPlayerInValidSide)
            {
                OpenDoor(); // 1. 在有效侧 → 开门
            }
            else // 2. 在无效侧（需要显示提示）
            {
                // 只有当玩家处于 'Out' 侧（或其他需要提示的一侧）时
                if (isPlayerInOutSide)
                {
                    if (doorHintText != null)
                    {
                        doorHintText.text = "This door does not open from this side.";
                        doorHintText.gameObject.SetActive(true);

                        // 停止旧的协程，启动新的协程
                        if (hideHintCoroutine != null)
                            StopCoroutine(hideHintCoroutine);

                        hideHintCoroutine = StartCoroutine(HideHintAfterSeconds(2f));
                    }

                    // ✨ 新增：在错误一侧尝试开门，播放“锁住/推不动”的声音
                    PlaySound(lockedSound);
                }
            }
        }

        // 可选：G键重置门状态（测试用）
        if (Input.GetKeyDown(KeyCode.G))
        {
            isDoorOpened = false;
            if (doorCollider != null && !doorCollider.isTrigger)
                doorCollider.enabled = true;
        }
    }

    // 播放开门动画
    private void OpenDoor()
    {
        isDoorOpened = true;

        // 确保开门动画播放前，提示立即消失
        if (hideHintCoroutine != null)
            StopCoroutine(hideHintCoroutine);

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);

        doorAnim.SetTrigger(openTriggerName);

        // ✨ 新增：播放成功开门的声音
        PlaySound(openSound);

        // 禁用门物理碰撞
        if (doorCollider != null && !doorCollider.isTrigger)
            doorCollider.enabled = false;
    }

    // ✨ 新增：通用的声音播放方法
    private void PlaySound(AudioClip clip)
    {
        if (doorAudioSource != null && clip != null)
        {
            doorAudioSource.PlayOneShot(clip);
        }
    }

    // UI 隐藏协程
    IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
        hideHintCoroutine = null;
    }
}