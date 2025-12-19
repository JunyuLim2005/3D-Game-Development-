using System.Collections;
using UnityEngine;

public class Spear : MonoBehaviour
{
    public Animator anim;
    public int damage = 25;
    private bool isActive = false;

    [Header("音效配置")]
    public AudioSource audioSource;    // 拖拽 AudioSource 组件
    public AudioClip spearUpSound;     // 刺出来的声音 (建议：金属摩擦或刺穿声)
    public AudioClip spearDownSound;   // 收回去的声音 (建议：机械收回声)

    private void Awake()
    {
        // 自动获取 AudioSource 组件
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActive) return;
        if (!other.CompareTag("Player")) return;

        isActive = true;

        // 播放弹出动画与声音
        anim.SetTrigger("Up");
        PlaySound(spearUpSound); //

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damage);
        }

        StartCoroutine(ResetTrap());
    }

    IEnumerator ResetTrap()
    {
        yield return new WaitForSeconds(2f);

        // 播放收回动画与声音
        anim.SetTrigger("Down");
        PlaySound(spearDownSound); //

        isActive = false;
    }

    // 通用的播放音效方法
    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip); // 使用 PlayOneShot 防止声音重叠冲突
        }
    }
}