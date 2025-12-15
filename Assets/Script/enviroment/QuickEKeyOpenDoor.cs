using UnityEngine;

public class TriggerAreaOpenDoor : MonoBehaviour
{
    [Header("核心配置")]
    public Animator doorAnim; // 拖拽门的Animator组件
    public string openTriggerName = "EldenOpen"; // 开门动画Trigger名称
    public string playerTag = "Player"; // 玩家标签（默认Player）

   public bool isPlayerInTrigger; // 玩家是否在检测区域内
    public bool isDoorOpened; // 门是否已打开

    private void Awake()
    {
        // 自动获取Animator组件
        if (doorAnim == null)
            doorAnim = GetComponent<Animator>();

        // 初始化状态
        isPlayerInTrigger = false;
        isDoorOpened = false;
    }

    // 玩家进入检测区域（Box Collider触发）
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
        // 仅响应玩家根物体（避免武器/子物体误触发）
        GameObject playerRoot = other.transform.root.gameObject;
        Debug.Log(playerRoot);
        if (playerRoot.CompareTag(playerTag))
        {
            Debug.Log("isTrigger");
            isPlayerInTrigger = true;
           
        }
    }

    // 玩家离开检测区域
    private void OnTriggerExit(Collider other)
    {
       
        GameObject playerRoot = other.transform.root.gameObject;
        if (playerRoot.CompareTag(playerTag))
        {
            isPlayerInTrigger = false;
            
        }
    }

    private void Update()
    {
        // 核心逻辑：检测区域内 + 门未开 + 按E键 → 开门
        if (isPlayerInTrigger && !isDoorOpened && Input.GetKeyDown(KeyCode.F))
        {
          
            OpenDoor();
        }
    }

    // 播放开门动画
    private void OpenDoor()
    {
        isDoorOpened = true; // 锁定，避免重复触发

        // 播放开门动画
        if (doorAnim != null)
        {
            doorAnim.SetTrigger(openTriggerName);
            
        }
        

        // 可选：禁用门的物理碰撞体（开门后不阻挡）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null && !doorCollider.isTrigger)
            doorCollider.enabled = false;
    }

    // 可选：按G键重置门状态（测试用）
    //private void LateUpdate()
    //{
    //    if (Input.GetKeyDown(KeyCode.G))
    //    {
    //        isDoorOpened = false;
    //        Collider doorCollider = GetComponent<Collider>();
    //        if (doorCollider != null && !doorCollider.isTrigger)
    //            doorCollider.enabled = true;
           
    //    }
    //}
}