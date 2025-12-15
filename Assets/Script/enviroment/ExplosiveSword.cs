using UnityEngine;

public class ExplosiveSword : MonoBehaviour
{
    [Header("【1】要把谁炸没？(场景里的物体)")]
    public GameObject targetSword; // 拖入场景里的：刀的模型
    public GameObject idleVFX;     // 拖入场景里的：那个一直在闪的常态特效

    [Header("【2】要产生什么爆炸？(Project里的预制体)")]
    public GameObject explosionPrefab; // 拖入文件夹里的：爆炸粒子 Prefab

    [Header("【3】其他配置")]
    public AudioClip explosionSound; // 爆炸声音
    public float vfxDuration = 3.0f; // 爆炸特效残留时间

    // 交互逻辑变量
    public string playerTag = "Player";
    private bool isPlayerInRange = false;
    private bool hasExploded = false; // 防止重复爆炸

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = true;
            Debug.Log("进入范围，按 F 摧毁神剑！");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
        }
    }

    private void Update()
    {
        // 核心逻辑：人在范围内 + 按F + 还没炸过
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F) && !hasExploded)
        {
            Explode();
        }
    }

    private void Explode()
    {
        hasExploded = true; // 标记为已爆炸

        // --- 步骤 1：生成爆炸效果 ---
        if (explosionPrefab != null)
        {
            // 在刀的位置生成爆炸
            // 注意：如果刀有父物体，transform.position 最好取 targetSword 的位置
            Vector3 spawnPos = transform.position;
            if (targetSword != null) spawnPos = targetSword.transform.position;

            GameObject boom = Instantiate(explosionPrefab, spawnPos, Quaternion.identity);

            // 3秒后销毁爆炸特效，不留垃圾
            Destroy(boom, vfxDuration);
        }

        // --- 步骤 2：播放声音 ---
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }

        // --- 步骤 3：摧毁旧物体 ---

        // 3.1 摧毁常态呼吸特效 (如果它没挂在刀下面，需要单独删)
        if (idleVFX != null)
        {
            Destroy(idleVFX);
        }

        // 3.2 摧毁刀的模型
        if (targetSword != null)
        {
            Destroy(targetSword);
        }

        // 3.3 (可选) 摧毁这个触发器脚本自己，或者关闭碰撞体，防止再触发
        // Destroy(gameObject, 0.1f); // 如果你想连触发器框框也一起删掉，就取消注释这行
        GetComponent<Collider>().enabled = false; // 最稳妥：只关闭碰撞，保留空物体
    }
}