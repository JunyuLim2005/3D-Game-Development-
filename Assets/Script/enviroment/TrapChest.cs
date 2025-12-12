using UnityEngine;

public class TrapChest : MonoBehaviour
{
    [Header("基础配置")]
    public Animator chestAnimator;
    public AudioSource chestAudioSource;
    public ParticleSystem openEffectParticle;
    public string playerTag = "Player"; // 玩家标签
    public float interactRange = 2f; // 可交互距离
    public float destroyDelay = 5f;

    [Header("陷阱配置")]
    public GameObject trapMonsterPrefab; // 拖拽要生成的怪物 Prefab
    public float spawnDistance = 2.0f; // 怪物在玩家身后多远生成 (例如 2 米)

    private bool isPlayerInRange;
    private bool isOpened;

    // 用于保存进入范围的玩家对象
    private GameObject playerObject;

    private void Awake()
    {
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
        isOpened = true;

        // 原始代码：禁用 Collider (如果宝箱根对象上挂的是 Mesh Collider，这行已经生效)
        GetComponent<Collider>().enabled = false;

        // 【新增代码开始】
        // 查找并禁用所有 Mesh Collider（包括子对象上的），确保玩家不会被模型的精确碰撞卡住
        MeshCollider[] meshColliders = GetComponentsInChildren<MeshCollider>();
        foreach (MeshCollider meshCol in meshColliders)
        {
            meshCol.enabled = false;
        }
        // 【新增代码结束】

        // 播放动画和音效
        chestAnimator.SetTrigger("OpenChest");
        if (chestAudioSource != null && chestAudioSource.clip != null)
        {
            chestAudioSource.Play();
        }
        if (openEffectParticle != null)
        {
            openEffectParticle.Play();
        }

        // ⬇️ 核心陷阱逻辑：生成怪物
        SpawnMonsterBehindPlayer();

        // 5秒后销毁宝箱
        Invoke(nameof(DestroyChest), destroyDelay);
    }

    // ⬇️ 新增方法：计算并生成怪物在玩家身后
    private void SpawnMonsterBehindPlayer()
    {
        if (trapMonsterPrefab == null || playerObject == null)
        {
            Debug.LogWarning("Trap Monster Prefab 未赋值 或 玩家对象未找到！");
            return;
        }

        Transform playerTransform = playerObject.transform;

        // 1. 获取玩家的反向（即玩家面向前，怪物应该在玩家背后）
        // playerTransform.forward 是玩家看向的方向
        Vector3 spawnDirection = -playerTransform.forward;

        // 2. 计算最终生成位置：玩家位置 + (反方向 * 距离)
        Vector3 spawnPosition = playerTransform.position + spawnDirection * spawnDistance;

        // 可选：将生成点抬高一点，防止卡在地面（如果玩家在斜坡上）
        // spawnPosition.y += 0.5f; 

        // 3. 实例化怪物，并让它面向玩家
        // 旋转角度：使用 Quaternion.LookRotation 让怪物面向玩家
        Quaternion spawnRotation = Quaternion.LookRotation(playerTransform.position - spawnPosition);

        GameObject newMonster = Instantiate(trapMonsterPrefab, spawnPosition, spawnRotation);

        Debug.Log("⚠️ 陷阱触发！怪物 " + newMonster.name + " 已在玩家身后生成！");

        // 可选：让怪物立即锁定玩家为目标（需要怪物的AI脚本支持）
        // if (newMonster.TryGetComponent<EnemyAI>(out EnemyAI ai))
        // {
        //      ai.SetTarget(playerObject);
        // }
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
            // 记录玩家对象
            playerObject = other.gameObject;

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
            // 清空玩家对象
            playerObject = null;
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
        // 确保 playerObject 总是最新的，以便在 OpenChest() 中使用
        if (other.CompareTag(playerTag))
        {
            playerObject = other.gameObject;
        }
    }
}