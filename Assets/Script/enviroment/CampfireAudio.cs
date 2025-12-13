using UnityEngine;

public class CampfireController : MonoBehaviour
{
    [Header("组件配置")]
    public AudioSource campfireAudioSource;
    public Light campfireLight;

    // ⚠️ 修改点：现在有两个变量，分别拖拽火焰和烟雾
    public ParticleSystem fireParticle;   // 拖拽火焰粒子
    public ParticleSystem smokeParticle;  // 拖拽烟雾粒子

    [Header("音效参数")]
    [Range(0, 1)] public float maxVolume = 1.0f;
    [Range(0, 0.1f)] public float minVolume = 0.05f;

    [Header("距离配置")]
    public float maxDistance = 15f;
    public float minDistance = 2f;

    private Transform playerTransform;
    private bool isPlayerInRange = false;
    private bool isIgnited = false;

    private void Awake()
    {
        if (campfireAudioSource == null) campfireAudioSource = GetComponent<AudioSource>();
        if (campfireLight == null) campfireLight = GetComponentInChildren<Light>();

        // 自动查找逻辑（仅作备用，建议手动拖拽）
        // 如果没拖拽，尝试在子物体里找
        if (fireParticle == null) fireParticle = transform.Find("Fire")?.GetComponent<ParticleSystem>();

        campfireAudioSource.loop = true;
        campfireAudioSource.spatialBlend = 1f;
        campfireAudioSource.volume = 0f;

        // 初始状态设为“熄灭”
        TurnOffCampfire();
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
        else
            Debug.LogError("未找到玩家！请确保玩家Tag设为Player");
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // 交互逻辑：玩家在范围内 + 未点燃 + 按下F键
        if (isPlayerInRange && !isIgnited && Input.GetKeyDown(KeyCode.F))
        {
            Ignite();
        }

        if (isIgnited)
        {
            UpdateAudioVolume();
        }
    }

    private void Ignite()
    {
        isIgnited = true;

        if (campfireLight != null) campfireLight.enabled = true;

        // ⚠️ 修改点：同时播放两个粒子系统
        if (fireParticle != null) fireParticle.Play();
        if (smokeParticle != null) smokeParticle.Play();

        PlayAudio();
        Debug.Log("篝火已点燃！");
    }

    private void TurnOffCampfire()
    {
        isIgnited = false;

        if (campfireLight != null) campfireLight.enabled = false;

        // ⚠️ 修改点：同时停止两个粒子系统
        if (fireParticle != null) fireParticle.Stop();
        if (smokeParticle != null) smokeParticle.Stop();

        StopAudio();
    }

    private void UpdateAudioVolume()
    {
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance > maxDistance)
        {
            campfireAudioSource.volume = 0;
            return;
        }

        if (!campfireAudioSource.isPlaying) campfireAudioSource.Play();

        if (distance <= minDistance)
        {
            campfireAudioSource.volume = maxVolume;
        }
        else
        {
            float volumeRatio = 1 - ((distance - minDistance) / (maxDistance - minDistance));
            float targetVolume = Mathf.Lerp(minVolume, maxVolume, volumeRatio);
            campfireAudioSource.volume = Mathf.Lerp(campfireAudioSource.volume, targetVolume, Time.deltaTime * 5f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (isIgnited) PlayAudio();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            campfireAudioSource.volume = 0;
        }
    }

    private void PlayAudio()
    {
        if (!campfireAudioSource.isPlaying && campfireAudioSource.clip != null)
            campfireAudioSource.Play();
    }

    private void StopAudio()
    {
        if (campfireAudioSource.isPlaying)
        {
            campfireAudioSource.Stop();
            campfireAudioSource.volume = 0f;
        }
    }
}