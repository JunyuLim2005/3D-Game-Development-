using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    [Header("运动设置")]
    public float rotateSpeed = 50f;
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;

    [Header("音效设置")]
    public AudioSource audioSource;
    public AudioClip ambientClip;
    [Range(0, 1)] public float volume = 1.0f;

    private Vector3 startPos;
    private bool isStopped = false;
    private bool isPlayerInRange = false; // ✨ 新增：标记玩家是否在可交互范围内

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (audioSource != null && ambientClip != null)
        {
            audioSource.clip = ambientClip;
            audioSource.loop = true;
            audioSource.volume = volume;
            audioSource.spatialBlend = 1f;
            audioSource.Play();
        }
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        // ✨ 修改：只有在范围内且按下 F 时才停止
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F) && !isStopped)
        {
            StopEffect();
        }

        if (isStopped) return;

        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    // ✨ 新增：检测玩家进入触发区
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("进入电力核心范围，按 F 停止");
        }
    }

    // ✨ 新增：检测玩家离开触发区
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    private void StopEffect()
    {
        isStopped = true;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            Debug.Log("电力核心已关闭");
        }
    }
}