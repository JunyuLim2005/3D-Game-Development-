using UnityEngine;

public class CampFire : Interactable
{
    [Header("升级配置")]
    public int lvlUpCoin = 1000;

    [Header("组件配置")]
    public AudioSource campfireAudioSource;
    public Light campfireLight;
    public ParticleSystem fireParticle;   // 拖拽火焰粒子
    public ParticleSystem smokeParticle;  // 拖拽烟雾粒子

    [Header("音效配置")]
    // ✨ 新增：点燃后持续循环的燃烧声 (在这里拖入持续燃烧音效)
    public AudioClip igniteLoopSFX;
    // ✨ 新增：点击交互时播放一次的声音 (在这里拖入点击/拾取音效)
    public AudioClip interactSFX;

    [Header("音效参数")]
    [Range(0, 1)] public float maxVolume = 1.0f;
    [Range(0, 0.1f)] public float minVolume = 0.05f;

    [Header("距离配置")]
    public float maxDistance = 15f;
    public float minDistance = 2f;

    private Transform playerTransform;
    private bool isIgnited = false;

    private void Awake()
    {
        // 组件初始化
        if (campfireAudioSource == null) campfireAudioSource = GetComponent<AudioSource>();
        if (campfireLight == null) campfireLight = GetComponentInChildren<Light>();

        // 自动查找火焰粒子 (如果未手动拖拽)
        if (fireParticle == null) fireParticle = transform.Find("Fire")?.GetComponent<ParticleSystem>();

        campfireAudioSource.loop = true;
        campfireAudioSource.spatialBlend = 1f;
        campfireAudioSource.volume = 0f;

        // ✨ 将持续点燃音效赋值给 AudioSource 的 Clip
        if (igniteLoopSFX != null) campfireAudioSource.clip = igniteLoopSFX;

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
        if (isIgnited)
        {
            UpdateAudioVolume();
        }
    }

    // --- 交互与升级逻辑 ---

    public string GetLevelUpPrompt(PlayerStats stats)
    {
        if (stats.currentMoney >= lvlUpCoin)
        {
            return "[F] Level Up( Cost: " + lvlUpCoin + " Coins)";
        }
        else
        {
            return "Not enough coins( Need: " + lvlUpCoin + "\nInventory: " + stats.currentMoney + ")";
        }
    }

    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);

        // ✨ 播放交互音效：只播一次，不影响持续燃烧声
        if (campfireAudioSource != null && interactSFX != null)
        {
            campfireAudioSource.PlayOneShot(interactSFX);
        }

        // 如果未点燃，点击交互时点燃
        if (!isIgnited)
        {
            Ignite();
        }

        // 升级判断
        if (manager.playerStats.currentMoney >= lvlUpCoin)
        {
            LvlUp(manager);
        }

        ActiveCampFire(manager);
    }

    public void ActiveCampFire(PlayerManager manager)
    {
        PlayerLocomotion playerLocomotion = manager.GetComponent<PlayerLocomotion>();
        AnimatorHandler animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();

        // 停止移动并播放拾取动画
        if (playerLocomotion != null) playerLocomotion.rigidbody.linearVelocity = Vector3.zero;

        // 切换场景中旧篝火的标签
        GameObject oldCampfire = GameObject.FindGameObjectWithTag("CampFire");
        if (oldCampfire != null && oldCampfire != this.gameObject)
        {
            oldCampfire.tag = "Interactable";
        }

        // 设置当前为活跃篝火
        gameObject.tag = "CampFire";
    }

    public void LvlUp(PlayerManager manager)
    {
        manager.playerStats.LvlUpUpdate(lvlUpCoin);
        lvlUpCoin = (int)(lvlUpCoin * 1.1);

        PlayerLevelPopUp popUp = manager.GetComponent<PlayerLevelPopUp>();
        if (popUp != null)
        {
            popUp.ShowLevelUp();
        }
    }

    // --- 视觉与音频控制 ---

    private void Ignite()
    {
        isIgnited = true;
        if (campfireLight != null) campfireLight.enabled = true;

        if (fireParticle != null) fireParticle.Play();
        if (smokeParticle != null) smokeParticle.Play();

        PlayAudio();
        Debug.Log("篝火已点燃！");
    }

    private void TurnOffCampfire()
    {
        isIgnited = false;
        if (campfireLight != null) campfireLight.enabled = false;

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