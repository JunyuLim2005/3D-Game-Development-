using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [Header("门配置")]
    public string triggerName = "Open"; // 门打开的动画Trigger名称
    public Animator doorAnim;           // 门的Animator组件

    [Header("敌人配置")]
    public EnemyCube targetEnemyCube;   // 拖拽Cube敌人（挂载了EnemyCube脚本的Cube）
    private bool isDoorOpened = false;  // 门是否已打开

    private void Awake()
    {
        // 自动获取门的Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        // 检测：敌人已死亡 + 门未打开 → 触发开门
        if (!isDoorOpened && IsEnemyDead())
        {
            OpenDoor();
        }
    }

    // 判断Cube敌人是否死亡
    private bool IsEnemyDead()
    {
        // 情况1：Cube被销毁（targetEnemyCube为null）
        if (targetEnemyCube == null)
            return true;
        // 情况2：Cube未销毁，但标记为死亡/失活
        return targetEnemyCube.isDead || !targetEnemyCube.gameObject.activeInHierarchy;
    }

    // 触发门打开动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 标记门已打开，避免重复触发
        doorAnim.SetTrigger(triggerName); // 播放开门动画
        Debug.Log("敌人已死亡，门已打开！");

        // 可选：禁用门的碰撞（如果门有Collider，防止阻挡玩家）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;
    }
}