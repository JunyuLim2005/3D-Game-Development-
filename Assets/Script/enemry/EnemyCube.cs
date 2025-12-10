using UnityEngine;

public class EnemyCube : MonoBehaviour
{
    public bool isDead = false;
    private bool canDetectCollision = false; // 碰撞检测开关

    private void Start()
    {
        // 开局延迟0.5秒激活碰撞检测，避免初始重叠触发
        Invoke(nameof(EnableCollisionDetect), 0.5f);
    }

    private void EnableCollisionDetect()
    {
        canDetectCollision = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 只有激活碰撞检测后，才判定死亡
        if (canDetectCollision && collision.gameObject.CompareTag("Player") && !isDead)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        gameObject.SetActive(false);
        Debug.Log("Cube敌人已死亡！");
    }
}