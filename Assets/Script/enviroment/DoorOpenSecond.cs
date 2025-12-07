using UnityEngine;

public class DoorOpenSecond : MonoBehaviour
{
    [Header("门配置")]
    public string triggerName = "Open"; // 门打开的动画Trigger名称
    public Animator doorAnim;           // 门的Animator组件

    [Header("玩家检测配置")]
    public string playerTag = "Player"; // 玩家标签（需和玩家GameObject的Tag一致）
    private bool isDoorOpened = false;  // 门是否已打开

    private void Awake()
    {
        // 自动获取门的Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();
    }

    // 玩家进入门的Box Collider触发区时触发
    private void OnTriggerEnter(Collider other)
    {
        // 仅当：检测到玩家 + 门未打开 → 触发开门
        if (other.CompareTag(playerTag) && !isDoorOpened)
        {
            OpenDoor();
        }
    }

    // 触发门打开动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 标记门已打开，避免重复触发
        doorAnim.SetTrigger(triggerName); // 播放开门动画
        Debug.Log("玩家进入触发区，门已打开！");

        // 禁用门的碰撞（防止开门后仍阻挡玩家）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;
    }

    // 可选：重置门状态（测试/场景复用用）
    public void ResetDoor()
    {
        isDoorOpened = false;
        // 重新启用Collider（恢复触发检测+碰撞）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = true;
        // 若需要关门，添加关闭动画逻辑
        // doorAnim.SetTrigger("Close");
    }
}
