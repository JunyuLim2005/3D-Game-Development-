using UnityEngine;

public class DestructibleWall : MonoBehaviour
{
    [Header("生命值与属性")]
    public int maxHealth = 3;       // 墙壁的最大生命值 (固定为3)
    // ⚠️ 移除 public int healthLevel = 1; (为了简化，不再需要这个变量)
    private int currentHealth;
    private bool isDestroyed = false;

    [Header("视觉与音效组件")]
    public GameObject crackedPrefab;  // 拖拽：裂纹/碎片模型 (第一次击中就显示)
    public GameObject destructionFXPrefab; // 拖拽：最终爆炸/碎片特效 (可选)
    public AudioSource hitAudioSource; // 拖拽：每次击打音效
    public AudioSource destroyAudioSource; // 拖拽：摧毁音效

    // 追踪碰撞体和渲染器
    private Collider wallCollider;
    private MeshRenderer wallRenderer;

    private void Awake()
    {
        // 简化初始化：直接使用 maxHealth = 3
        currentHealth = maxHealth;

        wallCollider = GetComponent<Collider>();
        wallRenderer = GetComponent<MeshRenderer>();

        // 隐藏初始裂纹模型（如果存在）
        if (crackedPrefab != null)
        {
            crackedPrefab.SetActive(false);
        }
    }

    // ⚠️ 移除 private int SetMaxHealthFromHealthLevel() 方法，因为不再需要

    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;

        // 确保 damage 至少是 1，确保每次攻击有效
        if (damage < 1) damage = 1;

        currentHealth -= damage;
        Debug.Log($"墙壁受到 {damage} 点伤害，剩余血量: {currentHealth}");

        PlayHitEffect();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            DestroyWall();
        }
    }

    // 对应您的受伤/击打效果
    private void PlayHitEffect()
    {
        // 播放击打音效
        if (hitAudioSource != null && hitAudioSource.clip != null)
        {
            hitAudioSource.Play();
        }

        // 🔥 简化视觉反馈：只要血量减少，立即显示裂纹 (一次性变化)
        if (crackedPrefab != null && !crackedPrefab.activeSelf)
        {
            crackedPrefab.SetActive(true);
        }
    }

    // 对应您的死亡/摧毁逻辑
    private void DestroyWall()
    {
        isDestroyed = true;
        Debug.Log("💥 隐藏墙壁已破坏！");

        // 1. 移除物理阻碍 (关键步骤)
        if (wallCollider != null)
        {
            wallCollider.enabled = false;
        }

        // 2. 隐藏墙壁本体（MeshRenderer）
        if (wallRenderer != null)
        {
            wallRenderer.enabled = false;
        }

        // 3. 播放最终的摧毁音效
        if (destroyAudioSource != null && destroyAudioSource.clip != null)
        {
            // 如果 hitAudioSource 还在播，可以先停掉
            if (hitAudioSource != null) hitAudioSource.Stop();

            // 播放摧毁音效
            destroyAudioSource.Play();
        }

        // 4. 实例化爆炸/碎片特效 (可选)
        if (destructionFXPrefab != null)
        {
            Instantiate(destructionFXPrefab, transform.position, Quaternion.identity);
        }

        // 移除脚本，完成生命周期
        Destroy(this);
    }
}