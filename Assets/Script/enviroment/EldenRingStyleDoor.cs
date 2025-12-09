using UnityEngine;

public class EldenRingStyleDoor : MonoBehaviour
{
    // 门的可开侧（法环风格：仅外侧/仅内侧）
    public enum DoorValidSide
    {
        Out,  // 只能从外侧开（比如地牢正门）
        In    // 只能从内侧开（比如捷径门）
    }

    [Header("核心配置")]
    public DoorValidSide doorValidSide; // 选择门能打开的侧
    public Animator doorAnim;           // 门的Animator组件
    public string openTriggerName = "EldenOpen"; // 开门动画Trigger
    public string playerTag = "Player"; // 玩家标签（默认Player）

    private bool isPlayerInValidSide;   // 玩家是否在「可开门侧」的触发区
    private bool isDoorOpened;          // 门是否已打开

    private void Awake()
    {
        doorAnim ??= GetComponent<Animator>();
        isPlayerInValidSide = false;
        isDoorOpened = false;
    }

    // 玩家进入触发区 → 判定是否在可开门侧
    private void OnTriggerEnter(Collider other)
    {
        // 仅响应玩家根物体（避免武器/子物体误触发）
        GameObject playerRoot = other.transform.root.gameObject;
        if (!playerRoot.CompareTag(playerTag)) return;

        // 判定触发区Tag，匹配门的可开侧
        if (playerRoot.CompareTag("Out") && doorValidSide == DoorValidSide.Out)
        {
            isPlayerInValidSide = true;
            Debug.Log("【法环风格】玩家进入外侧（可开门侧），按E开门");
        }
        else if (playerRoot.CompareTag("In") && doorValidSide == DoorValidSide.In)
        {
            isPlayerInValidSide = true;
            Debug.Log("【法环风格】玩家进入内侧（可开门侧），按E开门");
        }
        else
        {
            isPlayerInValidSide = false;
            Debug.Log("【法环风格】玩家进入不可开门侧，按E无法打开");
        }
    }

    // 玩家离开触发区 → 重置状态
    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag(playerTag))
        {
            isPlayerInValidSide = false;
            Debug.Log("【法环风格】玩家离开触发区，重置开门状态");
        }
    }

    private void Update()
    {
        // 核心逻辑：E键 + 门未开 + 玩家在可开门侧 → 开门
        if (Input.GetKeyDown(KeyCode.E) && !isDoorOpened)
        {
            if (isPlayerInValidSide)
            {
                OpenDoor(); // 符合侧判定 → 开门
            }
            else
            {
                Debug.Log("【法环风格】这扇门无法从这一侧打开"); // 复刻法环提示
            }
        }

        // 可选：G键重置门状态（测试用）
        if (Input.GetKeyDown(KeyCode.G))
        {
            isDoorOpened = false;
            Collider doorCollider = GetComponent<Collider>();
            if (doorCollider != null && !doorCollider.isTrigger)
                doorCollider.enabled = true;
            Debug.Log("【法环风格】门状态重置，可再次开门");
        }
    }

    // 播放开门动画（复刻法环开门逻辑）
    private void OpenDoor()
    {
        isDoorOpened = true;
        doorAnim.SetTrigger(openTriggerName);
        Debug.Log("【法环风格】按E开门，播放动画");

        // 禁用门物理碰撞（开门后不阻挡，贴合法环）
        Collider doorCollider = GetComponent<Collider>();
        if (doorCollider != null && !doorCollider.isTrigger)
            doorCollider.enabled = false;
    }
}