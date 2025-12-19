using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EndingInteraction : Interactable
{
    [Header("水面材质配置")]
    public Renderer waterRenderer;
    public string shallowColorName = "_ShallowColor";
    public string deepColorName = "_DeepColor";

    [Header("变色目标 (HDR)")]
    [ColorUsage(true, true)] public Color targetShallowBlue = new Color(0f, 0.6f, 1f, 2f);
    [ColorUsage(true, true)] public Color targetDeepBlue = new Color(0f, 0.2f, 0.5f, 2f);
    public float transitionDuration = 5f;

    [Header("视觉效果")]
    public ParticleSystem purificationParticles;
    public Volume globalVolume;

    [Header("相机镜头动画")]
    public Camera endingCamera;
    public float moveDistance = 3f;

    [Header("音效配置")]
    public AudioSource audioSource;
    public AudioClip burstSFX;     // 按下 F 瞬间的爆发音
    public AudioClip ambientMusic;  // 净化过程中的神圣背景音乐

    [Header("结局 UI 与跳转")]
    public GameObject endingUIPanel;
    public CanvasGroup fadeScreen;
    public string menuSceneName = "MainMenu";

    private bool isEndingTriggered = false;
    private bool isPlayerInRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }

    private void Update()
    {
        if (isPlayerInRange && !isEndingTriggered && Input.GetKeyDown(KeyCode.F))
        {
            PlayerManager manager = FindObjectOfType<PlayerManager>();
            if (manager != null) Interact(manager);
        }
    }

    public override void Interact(PlayerManager manager)
    {
        if (isEndingTriggered) return;
        isEndingTriggered = true;
        StartCoroutine(TriggerEndingSequence(manager));
    }

    IEnumerator TriggerEndingSequence(PlayerManager manager)
    {
        // 1. 冻结玩家
        PlayerLocomotion locomotion = manager.GetComponent<PlayerLocomotion>();
        if (locomotion != null) locomotion.rigidbody.linearVelocity = Vector3.zero;
        manager.enabled = false;

        // 2. 准备音效
        if (audioSource != null)
        {
            // 立即播放一次爆发音效
            if (burstSFX != null) audioSource.PlayOneShot(burstSFX);

            // 设置环境音乐淡入
            if (ambientMusic != null)
            {
                audioSource.clip = ambientMusic;
                audioSource.loop = true;
                audioSource.volume = 0;
                audioSource.Play();
            }
        }

        // 3. 准备相机
        Vector3 camStartPos = Vector3.zero;
        Vector3 camTargetPos = Vector3.zero;
        if (endingCamera != null)
        {
            Camera.main.gameObject.SetActive(false);
            endingCamera.gameObject.SetActive(true);
            camStartPos = endingCamera.transform.position;
            camTargetPos = camStartPos + endingCamera.transform.forward * moveDistance;
        }

        // 4. 后处理组件获取
        Bloom bloom = null;
        ColorAdjustments colorAdjust = null;
        if (globalVolume != null)
        {
            globalVolume.profile.TryGet<Bloom>(out bloom);
            globalVolume.profile.TryGet<ColorAdjustments>(out colorAdjust);

            if (bloom != null) bloom.intensity.value = 50f; // 爆发白闪
            if (colorAdjust != null) colorAdjust.postExposure.value = 3f; // 瞬间曝光增加
        }

        if (purificationParticles != null) purificationParticles.Play();

        // 5. 核心过渡循环
        Material waterMat = waterRenderer.material;
        Color startShallow = waterMat.GetColor(shallowColorName);
        Color startDeep = waterMat.GetColor(deepColorName);

        float elapsed = 0;
        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;
            float curve = Mathf.SmoothStep(0, 1, t); // 平滑插值

            // A. 水面与雾气变蓝
            waterMat.SetColor(shallowColorName, Color.Lerp(startShallow, targetShallowBlue, curve));
            waterMat.SetColor(deepColorName, Color.Lerp(startDeep, targetDeepBlue, curve));
            RenderSettings.fogColor = Color.Lerp(Color.red, Color.cyan, t);
            RenderSettings.fogDensity = Mathf.Lerp(0.05f, 0.01f, t);

            // B. 相机推进
            if (endingCamera != null)
                endingCamera.transform.position = Vector3.Lerp(camStartPos, camTargetPos, curve);

            // C. 听觉：环境音乐音量淡入
            if (audioSource != null && ambientMusic != null)
                audioSource.volume = t;

            // D. 视觉恢复：降低 Bloom 和曝光
            if (bloom != null) bloom.intensity.value = Mathf.Lerp(50f, 2f, curve);
            if (colorAdjust != null) colorAdjust.postExposure.value = Mathf.Lerp(3f, 0f, curve);

            yield return null;
        }

        // 6. 结局展示与黑屏跳转
        if (endingUIPanel != null) endingUIPanel.SetActive(true);
        yield return new WaitForSeconds(3f);

        if (fadeScreen != null)
        {
            float fElapsed = 0;
            while (fElapsed < 2f)
            {
                fElapsed += Time.deltaTime;
                fadeScreen.alpha = fElapsed / 2f;
                yield return null;
            }
        }
        SceneManager.LoadScene(menuSceneName);
    }
}