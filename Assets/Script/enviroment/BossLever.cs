using UnityEngine;

public class BossLever : MonoBehaviour
{
    [Header("关联设置")]
    public BossDoor targetDoor; // ⚠️ 必须拖拽场景里的【Boss门】物体到这里

    [Header("拉杆组件")]
    public Animator leverAnimator;      // 拉杆自己的动画（从左扳到右）
    public AudioSource leverAudioSource;// 拉杆被扳动时的“咔哒”声
    public string pullTriggerName = "Pull"; // 拉杆动画的 Trigger 名字

    [Header("交互设置")]
    public float interactRange = 2.0f;  // 玩家必须站多近

    private Transform playerTransform;
    private bool isPlayerInRange = false;
    private bool isPulled = false;      // 标记拉杆是否已经被拉过了

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;

        if (leverAnimator == null) leverAnimator = GetComponent<Animator>();
        if (leverAudioSource == null) leverAudioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // 条件：玩家在范围内 + 拉杆没被拉过 + 按下F键
        if (isPlayerInRange && !isPulled && Input.GetKeyDown(KeyCode.F))
        {
            PullLever();
        }
    }

    private void PullLever()
    {
        isPulled = true;

        // 1. 播放拉杆自身的动画（扳动）
        if (leverAnimator != null)
        {
            leverAnimator.SetTrigger(pullTriggerName);
        }

        // 2. 播放拉杆自身的音效（咔哒声）
        if (leverAudioSource != null)
        {
            leverAudioSource.Play();
        }

        // 3. 【关键】通知门打开
        if (targetDoor != null)
        {
            // 延迟一点点开门，让玩家先听到拉杆的声音（可选，这里设为0.5秒）
            Invoke(nameof(TriggerDoorOpen), 0.5f);
        }
        else
        {
            Debug.LogError("⚠️ 忘记把 BossDoor 拖给 BossLever 脚本了！");
        }
    }

    // 实际去调用门的脚本
    private void TriggerDoorOpen()
    {
        targetDoor.OpenTheDoor();
    }

    // 触发检测逻辑
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }
}