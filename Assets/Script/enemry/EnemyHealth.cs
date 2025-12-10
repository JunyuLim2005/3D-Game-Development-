using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public bool isDead = false; // 死亡标记（给门脚本检测用）

    // Cube碰到玩家时触发
    private void OnCollisionEnter(Collision collision)
    {
        // 检测碰撞对象是否是玩家（标签为Player）
        if (collision.gameObject.CompareTag("Player") && !isDead)
        {
            Die();
        }
    }

    // 敌人死亡逻辑
    private void Die()
    {
        isDead = true;
        // 可选：隐藏Cube（替代销毁，方便测试）
        gameObject.SetActive(false);
        // 若要直接销毁，取消下面注释：
        // Destroy(gameObject);
        Debug.Log("Cube敌人已死亡！");
    }
}
