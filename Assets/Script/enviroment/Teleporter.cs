using UnityEngine;
using System.Collections;

public class Teleporter : MonoBehaviour
{
    [Header("传送配置")]
    public Transform teleportTarget;
    public string playerTag = "Player";

    [Header("特效与过渡配置")]
    public ParticleSystem teleportEffect;

    // 控制淡入/淡出的速度。例如 1.0s 变黑，1.0s 变亮。
    public float transitionTime = 1.0f;

    // 新增：控制屏幕完全变黑后，保持黑屏状态的时间。
    public float blackScreenHoldTime = 1.0f; // 默认保持 1.0 秒

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag) && !isTeleporting)
        {
            if (teleportTarget == null)
            {
                Debug.LogError("传送目标点未设置！无法传送。", this);
                return;
            }

            StartCoroutine(TeleportSequence(other.transform.root));
        }
    }

    private IEnumerator TeleportSequence(Transform playerRoot)
    {
        isTeleporting = true;

        // ---------------------------------------------------
        // 阶段 1: 屏幕淡出 (变黑)
        // ---------------------------------------------------

        // 播放特效
        if (teleportEffect != null)
        {
            ParticleSystem newEffect = Instantiate(teleportEffect, playerRoot.position, Quaternion.identity);
            newEffect.Play();
            Destroy(newEffect.gameObject, 5f);
        }

        // 调用淡出，并等待淡出完成
        if (ScreenFader.Instance != null)
        {
            // 淡出时长为 transitionTime
            ScreenFader.Instance.FadeOut(transitionTime);
        }
        yield return new WaitForSeconds(transitionTime); // 等待屏幕完全变黑

        // ---------------------------------------------------
        // 阶段 2: 执行传送和黑屏停留 (屏幕已全黑)
        // ---------------------------------------------------

        // **现在执行传送：确保在屏幕完全变黑的状态下完成**
        playerRoot.position = teleportTarget.position;
        Debug.Log($"玩家已传送到 {teleportTarget.name}", this);

        // **新增：保持黑屏一段时间**
        yield return new WaitForSeconds(blackScreenHoldTime);

        // ---------------------------------------------------
        // 阶段 3: 屏幕淡入 (变亮)
        // ---------------------------------------------------

        // 调用淡入，并等待淡入完成
        if (ScreenFader.Instance != null)
        {
            // 淡入时长为 transitionTime
            ScreenFader.Instance.FadeIn(transitionTime);
        }
        yield return new WaitForSeconds(transitionTime);

        isTeleporting = false;
    }
}