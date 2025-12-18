using UnityEngine;

public class DestructibleWall : MonoBehaviour
{
    [Header("生命值与属性")]
    public int maxHealth = 3;
    private int currentHealth;
    private bool isDestroyed = false;

    [Header("掉落配置")]
    public bool canDropMoney = true; // 是否可以掉落钱

    [Header("视觉与音效组件")]
    public GameObject crackedPrefab;
    public GameObject destructionFXPrefab;
    public AudioSource hitAudioSource;
    public AudioSource destroyAudioSource;

    private Collider wallCollider;
    private MeshRenderer wallRenderer;

    private void Awake()
    {
        currentHealth = maxHealth;
        wallCollider = GetComponent<Collider>();
        wallRenderer = GetComponent<MeshRenderer>();

        if (crackedPrefab != null) crackedPrefab.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;
        if (damage < 1) damage = 1;

        currentHealth -= damage;
        PlayHitEffect();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            DestroyWall();
        }
    }

    private void PlayHitEffect()
    {
        if (hitAudioSource != null) hitAudioSource.Play();
        if (crackedPrefab != null && !crackedPrefab.activeSelf) crackedPrefab.SetActive(true);
    }

    private void DestroyWall()
    {
        isDestroyed = true;

        // --- 新增：给玩家随机钱的逻辑 ---
        if (canDropMoney)
        {
            // 寻找场景中的玩家 (通过 Tag)
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerStats stats = player.GetComponentInChildren<PlayerStats>();
                if (stats != null)
                {
                    int droppedMoney = Random.Range(0, 51); // 0-50 随机
                    stats.currentMoney += droppedMoney;
                    Debug.Log($"破坏箱子获得了 {droppedMoney} 金币！");
                }
            }
        }
        // ------------------------------

        if (wallCollider != null) wallCollider.enabled = false;
        if (wallRenderer != null) wallRenderer.enabled = false;

        if (destroyAudioSource != null)
        {
            if (hitAudioSource != null) hitAudioSource.Stop();
            destroyAudioSource.Play();
        }

        if (destructionFXPrefab != null)
        {
            Instantiate(destructionFXPrefab, transform.position, Quaternion.identity);
        }

        Destroy(this);
    }
}