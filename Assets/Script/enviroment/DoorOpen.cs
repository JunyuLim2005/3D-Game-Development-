using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [Header("门配置")]
    public string triggerName = "Open"; // 门打开的动画Trigger名称
    public Animator doorAnim;           // 门的Animator组件

    [Header("敌人配置")]
    // ⚠️ 修改点：这里将类型从 EnemyCube 改为了 EnemyStats
    public EnemyStats targetEnemy;   // 请在Inspector中拖拽挂载了EnemyStats的那个敌人对象

    private bool isDoorOpened = false;  // 门是否已打开

    private void Awake()
    {
        // 自动获取门的Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        // 如果门没开，且敌人死了，就开门
        if (!isDoorOpened && IsEnemyDead())
        {
            OpenDoor();
        }
    }

    // 判断敌人是否死亡
    private bool IsEnemyDead()
    {
        // 情况1：敌人对象直接被销毁了（targetEnemy为空）
        if (targetEnemy == null)
            return true;

        // 情况2：敌人还在，读取 EnemyStats 脚本中的 isDead 变量
        // ⚠️ 修改点：直接读取 EnemyStats 中的 public bool isDead
        return targetEnemy.isDead;
    }

    // 触发门打开动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 标记门已打开，避免重复触发
        doorAnim.SetTrigger(triggerName); // 播放开门动画
        Debug.Log("检测到 EnemyStats 死亡，门已打开！");

        // 可选：禁用门的碰撞（如果门有Collider，防止阻挡玩家）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;
    }
}