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

    [Header("奖励配置")] // ✨ 新增：金币奖励范围
    public int minCoin = 50;
    public int maxCoin = 200;

    private bool isPlayerInRange; // 玩家是否在范围内
    private bool isOpened; // 宝箱是否已打开
    private GameObject playerObject; // ✨ 新增：用来缓存当前在范围内的玩家物体

    private void Awake()
    {
        // 自动获取组件（未手动赋值时）
        if (chestAnimator == null) chestAnimator = GetComponent<Animator>();
        if (chestAudioSource == null) chestAudioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // 仅当：玩家在范围内 + 宝箱未打开 + 按F键 → 打开宝箱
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

        // ✨✨✨ 新增核心逻辑：给玩家加钱 ✨✨✨
        if (playerObject != null)
        {
            // 尝试从玩家物体或其子物体上获取 PlayerStats 组件
            // (参考了你 Gem.cs 中的 GetComponentInChildren 用法)
            PlayerStats playerStats = playerObject.GetComponentInChildren<PlayerStats>();

            if (playerStats != null)
            {
                int coinAmount = Random.Range(minCoin, maxCoin); // 生成随机金币数量
                playerStats.currentMoney += coinAmount; // 加钱
                Debug.Log($"宝箱开启！获得金币: {coinAmount}，当前总金币: {playerStats.currentMoney}");
            }
            else
            {
                Debug.LogWarning("未在玩家身上找到 PlayerStats 组件，无法增加金币！");
            }
        }
        // ✨✨✨ 结束 ✨✨✨

        // 播放打开动画（不会自动关闭）
        if (chestAnimator != null)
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
            if (distance <= interactRange)
            {
                isPlayerInRange = true;
                playerObject = other.gameObject; // ✨ 新增：记录是谁进来了
            }
        }
    }

    // 玩家离开触发区
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
            playerObject = null; // ✨ 新增：玩家走了，清空记录
        }
    }

    // 玩家在区内移动时，实时检测距离
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(playerTag) && !isOpened)
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);
            bool inRange = distance <= interactRange;

            isPlayerInRange = inRange;

            // ✨ 确保在 Stay 期间也能获取到玩家对象（防止 Enter 时距离不够但 Stay 时走近了）
            if (inRange)
            {
                playerObject = other.gameObject;
            }
            else if (playerObject == other.gameObject)
            {
                // 如果是同一个玩家但走出了距离，暂时设为 null 防止误开
                playerObject = null;
            }
        }
    }
}