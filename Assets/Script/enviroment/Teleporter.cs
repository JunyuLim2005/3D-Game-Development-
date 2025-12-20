using UnityEngine;
using System.Collections;

public class Teleporter : MonoBehaviour
{
    [Header("传送配置")]
    public Transform teleportTarget;
    public string playerTag = "Player";
    public KeyCode interactKey = KeyCode.F; // ✨ 新增：交互按键

    [Header("特效与过渡配置")]
    public ParticleSystem teleportEffect;
    public float transitionTime = 1.0f;
    public float blackScreenHoldTime = 1.0f;

    private bool isTeleporting = false;
    private bool isPlayerInZone = false; // ✨ 新增：玩家是否在区域内
    private Transform detectedPlayerRoot; // ✨ 新增：缓存玩家引用

    private void Update()
    {
        // ✨ 新增：只有当玩家在区域内、没在传送中、且按下 F 键时触发
        if (isPlayerInZone && !isTeleporting && Input.GetKeyDown(interactKey))
        {
            if (teleportTarget == null)
            {
                Debug.LogError("传送目标点未设置！无法传送。", this);
                return;
            }

            StartCoroutine(TeleportSequence(detectedPlayerRoot));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // ✨ 修改：只记录状态，不直接开始传送
        if (other.CompareTag(playerTag))
        {
            isPlayerInZone = true;
            detectedPlayerRoot = other.transform.root;
            Debug.Log("按 F 键进行传送"); // 可以在这里添加 UI 提示的逻辑
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // ✨ 新增：离开区域清除状态
        if (other.CompareTag(playerTag))
        {
            isPlayerInZone = false;
            detectedPlayerRoot = null;
        }
    }

    private IEnumerator TeleportSequence(Transform playerRoot)
    {
        isTeleporting = true;

        // 阶段 1: 屏幕淡出 (变黑)
        if (teleportEffect != null)
        {
            ParticleSystem newEffect = Instantiate(teleportEffect, playerRoot.position, Quaternion.identity);
            newEffect.Play();
            Destroy(newEffect.gameObject, 5f);
        }

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeOut(transitionTime);
        }
        yield return new WaitForSeconds(transitionTime);

        // 阶段 2: 执行传送和黑屏停留
        playerRoot.position = teleportTarget.position;
        Debug.Log($"玩家已传送到 {teleportTarget.name}", this);

        yield return new WaitForSeconds(blackScreenHoldTime);

        // 阶段 3: 屏幕淡入 (变亮)
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeIn(transitionTime);
        }
        yield return new WaitForSeconds(transitionTime);

        isTeleporting = false;
    }
}