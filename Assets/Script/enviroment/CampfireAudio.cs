using UnityEngine;

public class CampfireAudio : MonoBehaviour
{
    [Header("音效配置")]
    public AudioSource campfireAudioSource; // 拖拽篝火的AudioSource组件
    [Range(0, 1)] public float maxVolume = 1.0f; // 最近距离时的最大音量
    [Range(0, 0.1f)] public float minVolume = 0.05f; // 最远距离时的最小音量（避免完全无声）

    [Header("距离配置")]
    public float maxDistance = 15f; // 能听到音效的最大距离（和Sphere Collider半径一致）
    public float minDistance = 2f; // 音量最大的最近距离（玩家靠近篝火2米内，音量最大）

    private Transform playerTransform; // 玩家Transform（缓存，避免重复查找）
    private bool isPlayerInRange = false; // 玩家是否在触发区内

    private void Awake()
    {
        // 自动获取AudioSource组件（若未手动赋值）
        if (campfireAudioSource == null)
            campfireAudioSource = GetComponent<AudioSource>();

        // 初始化音效设置（防止手动配置错误）
        campfireAudioSource.loop = true;
        campfireAudioSource.spatialBlend = 1f; // 强制3D音效
        campfireAudioSource.volume = 0f; // 初始音量0
    }

    private void Start()
    {
        // 找到玩家（按标签，需确保玩家Tag为"Player"）
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
        else
            Debug.LogError("未找到玩家！请确保玩家Tag设为Player");
    }

    private void Update()
    {
        // 玩家在触发区内时，实时更新音量
        if (isPlayerInRange && playerTransform != null)
            UpdateAudioVolume();
    }

    // 核心：根据玩家距离更新音量
    private void UpdateAudioVolume()
    {
        // 计算玩家与篝火的距离
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        // 距离超出最大范围 → 停止音效
        if (distance > maxDistance)
        {
            StopAudio();
            return;
        }

        // 距离在最小范围内 → 音量最大
        if (distance <= minDistance)
        {
            campfireAudioSource.volume = maxVolume;
            return;
        }

        // 距离在[min, max]之间 → 线性插值计算音量（近大远小）
        float volumeRatio = 1 - ((distance - minDistance) / (maxDistance - minDistance));
        float targetVolume = Mathf.Lerp(minVolume, maxVolume, volumeRatio);
        // 平滑过渡音量（避免突变）
        campfireAudioSource.volume = Mathf.Lerp(campfireAudioSource.volume, targetVolume, Time.deltaTime * 5f);
    }

    // 玩家进入触发区 → 播放音效
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            PlayAudio();
        }
    }

    // 玩家离开触发区 → 停止音效
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            StopAudio();
        }
    }

    // 播放音效（确保只播放一次）
    private void PlayAudio()
    {
        if (!campfireAudioSource.isPlaying && campfireAudioSource.clip != null)
            campfireAudioSource.Play();
    }

    // 停止音效并重置音量
    private void StopAudio()
    {
        if (campfireAudioSource.isPlaying)
        {
            campfireAudioSource.Stop();
            campfireAudioSource.volume = 0f;
        }
    }

    // 可选：场景切换时停止音效
    private void OnDisable()
    {
        StopAudio();
    }
}