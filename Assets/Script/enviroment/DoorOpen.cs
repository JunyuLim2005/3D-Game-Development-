using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [Header("门配置")]
    public string triggerName = "Open"; // 门打开的动画Trigger名称
    public Animator doorAnim;           // 门的Animator组件

    [Header("敌人配置")]
    public EnemyStats targetEnemy;   // 请在Inspector中拖拽挂载了EnemyStats的那个敌人对象

    [Header("音效配置")]
    public AudioSource audioSource;  // 拖入 AudioSource 组件
    public AudioClip stoneDoorSFX;   // 拖入石门开启音效
    [Range(0, 1)] public float volume = 1.0f; // 控制音效音量

    private bool isDoorOpened = false;  // 门是否已打开

    private void Awake()
    {
        // 自动获取门的Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();

        // 如果没拖拽，尝试自动获取当前物体上的 AudioSource
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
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
        if (targetEnemy == null)
            return true;

        return targetEnemy.isDead;
    }

    // 触发门打开动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 标记门已打开，避免重复触发

        // 1. 播放开门动画
        if (doorAnim != null)
            doorAnim.SetTrigger(triggerName);

        // 2. ✨ 播放石门音效
        if (audioSource != null && stoneDoorSFX != null)
        {
            audioSource.PlayOneShot(stoneDoorSFX, volume);
            Debug.Log("播放石门开启音效！");
        }

        Debug.Log("检测到 EnemyStats 死亡，门已打开！");

        // 可选：禁用门的碰撞
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null)
            doorCollider.enabled = false;
    }
}