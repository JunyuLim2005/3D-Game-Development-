using UnityEngine;

public class Spear : MonoBehaviour
{

    public Animator anim;
    public int damage = 25;
    private bool isActive = false;  // 防止重复触发


    private void OnTriggerEnter(Collider other)
    {
        if (isActive) return;  // 如果正在运行，就不重复触发
        if (!other.CompareTag("Player")) return;

        isActive = true;

        // 伤害玩家
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damage);
        }

        // 播放冒尖动画
        anim.SetTrigger("Up");

        // 延迟2秒后回去
        Invoke(nameof(ResetTrap), 2f);
    }

    void ResetTrap()
    {
        anim.SetTrigger("Down");
        isActive = false;  // 允许再次触发
    }
}
