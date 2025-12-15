using UnityEngine;
using System.Collections;

public class UnifiedAxeTrap : MonoBehaviour
{
    [Header("摆动配置")]
    public float speed = 2.0f;           // 摆动速度
    public float angleLimit = 75.0f;     // 最大摆动角度
    public bool randomStart = true;
    public float rotationAxis = 90f;     // ⚠️ 关键：这里调整到 90 度，模拟绕Y轴摆动

    [Header("伤害配置")]
    [SerializeField] private int damage = 50;           // 伤害值
    [SerializeField] private float damageCooldown = 1.0f; // 冷却时间
    private bool canDamage = true;

    [Header("击退配置")]
    [SerializeField] private float knockbackForce = 15f; // 推力大小
    [SerializeField] private float upwardLift = 0.5f;    // 向上抬的力

    private float randomOffset;

    // ⚠️ 确保这个物体上有 Collider 并勾选 Is Trigger

    private void Start()
    {
        if (randomStart)
            randomOffset = Random.Range(0f, 10f);

        // 初始化时，如果你的模型是整体，请确保 Collider 能够覆盖斧头刃
        // 建议在这里加上一个 Debug.Log 提醒您检查 Collider
        Debug.Log("请确保该物体或子物体上的 Collider 勾选了 Is Trigger 并覆盖了斧头刃。");
    }

    private void Update()
    {
        // === 1. 摆动逻辑 ===

        float angle = angleLimit * Mathf.Sin((Time.time + randomOffset) * speed);

        // ⚠️ 关键步骤：请在这里测试哪个轴能实现左右摇摆
        // 假设您的模型现在是直接向下的，那么：

        // ➡️ 方案 A：绕 Z 轴摆动 (这是最符合逻辑的左右摆动轴)
        transform.localRotation = Quaternion.Euler(0, 0, angle);

        // ➡️ 方案 B：绕 Y 轴摆动 (如果 Z 轴是原地自转，就试试 Y 轴)
        // transform.localRotation = Quaternion.Euler(0, angle, 0); 

        // ➡️ 方案 C：绕 X 轴摆动 (如果上面两个都不行，试试 X 轴，这通常是前后摆动)
        // transform.localRotation = Quaternion.Euler(angle, 0, 0); 

        // 请只保留您测试成功的那个轴的 Quaternion.Euler(x, y, z) 代码，并注释掉其他两个。

        // === 2. 伤害和冷却逻辑 (保持不变) ===
        // ... 下面的 OnTriggerStay, ApplyKnockback, DamageCooldown 保持不变 ...
    }

    // === 2. 伤害和冷却逻辑 (OnTriggerStay) ===

    private void OnTriggerEnter(Collider other)
    {
        // 如果斧头模型是整体，这个 Enter 确保了第一次接触时会施加推力
        if (other.CompareTag("Player"))
        {
            // 立即施加击退力
            ApplyKnockback(other);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!canDamage) return;

        if (other.CompareTag("Player"))
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(damage);
                //ApplyKnockback(other); // 造成伤害时同时击退
                StartCoroutine(DamageCooldown());
            }
        }
    }

    // === 3. 击退逻辑 (从之前的脚本中合并过来) ===

    private void ApplyKnockback(Collider player)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 pushDirection = (player.transform.position - transform.position).normalized;
            pushDirection.y += upwardLift;
            pushDirection.Normalize();

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(pushDirection * knockbackForce, ForceMode.Impulse);
        }
    }

    private IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}