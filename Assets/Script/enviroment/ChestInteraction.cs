using UnityEngine;

public class SimpleChest : MonoBehaviour
{
    [Header("基础配置")]
    public Animator chestAnimator; // 拖拽宝箱的Animator组件
    public AudioSource chestAudioSource; // 拖拽宝箱的AudioSource（可选）
    public ParticleSystem openEffectParticle;
    public string playerTag = "Player"; // 玩家标签
    public float interactRange = 2f; // 可交互距离（2米内按E生效）
    public float destroyDelay = 5f;

    private bool isPlayerInRange; // 玩家是否在范围内
    private bool isOpened; // 宝箱是否已打开

    private void Awake()
    {
        // 自动获取组件（未手动赋值时）
        if (chestAnimator == null) chestAnimator = GetComponent<Animator>();
        if (chestAudioSource == null) chestAudioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // 仅当：玩家在范围内 + 宝箱未打开 + 按E键 → 打开宝箱
        if (isPlayerInRange && !isOpened && Input.GetKeyDown(KeyCode.F))
        {
            OpenChest();
        }
    }

    // 打开宝箱核心逻辑
    private void OpenChest()
    {
        isOpened = true; // 锁定宝箱，避免重复触发
        GetComponent<Collider>().enabled = false; // 禁用碰撞，防止后续误检测

        // 播放打开动画（不会自动关闭）
        chestAnimator.SetTrigger("OpenChest");

        // 播放音效（可选）
        if (chestAudioSource != null && chestAudioSource.clip != null)
        {
            chestAudioSource.Play();
        }

        if (openEffectParticle != null)
        {
            openEffectParticle.Play();
        }

        // 5秒后销毁宝箱（消失）
        Invoke(nameof(DestroyChest), destroyDelay);
    }

    private void DestroyChest()
    {
        Destroy(gameObject);
    }


    // 玩家进入触发区
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            // 检测实际距离，避免穿透触发
            float distance = Vector3.Distance(transform.position, other.transform.position);
            isPlayerInRange = distance <= interactRange;
        }
    }

    // 玩家离开触发区
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
        }
    }

    // 玩家在区内移动时，实时检测距离
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(playerTag) && !isOpened)
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);
            isPlayerInRange = distance <= interactRange;
        }
    }
}