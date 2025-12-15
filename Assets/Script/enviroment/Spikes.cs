using UnityEngine;
using System.Collections;

public class Spikes : MonoBehaviour
{
    [Header("伤害配置")]
    [SerializeField] private int damage = 25;
    [SerializeField] private float damageCooldown = 2f;

    [Header("音效配置")] // ✨ 新增：音效部分
    public AudioSource audioSource; // 拖拽 AudioSource 组件
    public AudioClip burnSound;     // 拖拽 "燃烧" 或 "受伤" 的音效

    private bool canDamage = true;

    private void Awake()
    {
        // 自动获取 AudioSource
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!canDamage) return; // 冷却中不造成伤害

        // 检查是不是玩家
        // 注意：这里最好确保存进来的是玩家，避免怪物走进岩浆也触发声音（除非你想要那样）
        if (other.CompareTag("Player"))
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(damage);

                // ✨ 新增：播放烧伤音效
                PlayBurnSound();

                StartCoroutine(DamageCooldown());
            }
        }
    }

    private void PlayBurnSound()
    {
        if (audioSource != null && burnSound != null)
        {
            // 使用 PlayOneShot 允许声音叠加（如果冷却时间很短的话）
            audioSource.PlayOneShot(burnSound);
        }
    }

    private IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}