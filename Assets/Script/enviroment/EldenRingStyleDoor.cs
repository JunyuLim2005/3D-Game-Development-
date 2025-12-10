using UnityEngine;
using TMPro;
using System.Collections;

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
    private bool isPlayerInOutSide;
    private bool isDoorOpened;          // 门是否已打开
    Collider doorCollider;
    GameObject doorTag;

    [Header("UI 提示")]
    public TMP_Text doorHintText;   // Canvas里的提示文字
    private Coroutine hideHintCoroutine;


    private void Awake()
    {
        doorTag = this.gameObject;
        doorCollider = GetComponent<Collider>();
        doorAnim ??= GetComponent<Animator>();
        isPlayerInValidSide = false;
        isDoorOpened = false;

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);

    }

    // 玩家进入触发区 → 判定是否在可开门侧
    private void OnTriggerEnter(Collider other)
    {
        // 仅响应玩家根物体（避免武器/子物体误触发）
        if (!other.CompareTag(playerTag)) return;

        // 判定触发区Tag，匹配门的可开侧
        if (doorTag.CompareTag("Out") && doorValidSide == DoorValidSide.Out)
        {
            isPlayerInValidSide = true;
            isPlayerInOutSide = true;   // ✅ 在 Out

        }
        else if (doorTag.CompareTag("In") && doorValidSide == DoorValidSide.In)
        {
            isPlayerInValidSide = true;
            isPlayerInOutSide = false;  // ✅ 在 In

        }
        else
        {
            isPlayerInValidSide = false;
            isPlayerInOutSide = doorTag.CompareTag("Out");

        }
    }

    // 玩家离开触发区 → 重置状态
    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag(playerTag))
        {
            isPlayerInValidSide = false;
            isPlayerInOutSide = false;


            if (doorHintText != null)
                doorHintText.gameObject.SetActive(false);
        }

        if (hideHintCoroutine != null)
        {
            StopCoroutine(hideHintCoroutine);
            hideHintCoroutine = null;
        }

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);

    }

    private void Update()
    {
        // 核心逻辑：E键 + 门未开 + 玩家在可开门侧 → 开门
        if (Input.GetKeyDown(KeyCode.F) && !isDoorOpened)
        {
            if (isPlayerInValidSide)
            {
                OpenDoor(); // 符合侧判定 → 开门
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.F) && !isDoorOpened)
                {
                    if (!isPlayerInOutSide)
                        return; // ❌ 不在 Out，直接什么都不做

                    if (isPlayerInValidSide)
                    {
                        OpenDoor();
                    }
                    else
                    {
                        if (doorHintText != null)
                        {
                            doorHintText.text = "This door does not open from this side.";
                            doorHintText.gameObject.SetActive(true);


                            if (hideHintCoroutine != null)
                                StopCoroutine(hideHintCoroutine);

                            hideHintCoroutine = StartCoroutine(HideHintAfterSeconds(2f));
                        }
                    }
                }
            }


        }

        // 可选：G键重置门状态（测试用）
        if (Input.GetKeyDown(KeyCode.G))
        {
            isDoorOpened = false;

            if (doorCollider != null && !doorCollider.isTrigger)
                doorCollider.enabled = true;

        }
    }

    // 播放开门动画（复刻法环开门逻辑）
    private void OpenDoor()
    {
        isDoorOpened = true;
        doorAnim.SetTrigger(openTriggerName);


        // 禁用门物理碰撞（开门后不阻挡，贴合法环）
        if (doorCollider != null && !doorCollider.isTrigger)
            doorCollider.enabled = false;
    }

    IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);

        hideHintCoroutine = null;
    }

}