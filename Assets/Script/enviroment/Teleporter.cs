using UnityEngine;
using System.Collections;

public class Teleporter : MonoBehaviour
{
    [Header("传送配置")]
    public Transform teleportTarget;
    public string playerTag = "Player";

    [Header("特效与过渡配置")]

    public ParticleSystem teleportEffect;

    public float transitionTime = 1.0f;

    private bool isTeleporting = false; 

    // 关键函数：当另一个Collider进入触发器时调用
    private void OnTriggerEnter(Collider other)
    {
        // 1. 检查进入触发器的对象是否为玩家
        // 2. 检查是否正在传送中
        if (other.CompareTag(playerTag) && !isTeleporting)
        {
            if (teleportTarget == null)
            {
                Debug.LogError("传送目标点未设置！无法传送。", this);
                return;
            }

            // 启动传送序列，并传入玩家的根对象
            StartCoroutine(TeleportSequence(other.transform.root));
        }
    }

    // 核心协程：控制传送的节奏、特效和延迟
    private IEnumerator TeleportSequence(Transform playerRoot)
    {
        // ... (初始化代码)

        // 阶段 1: 屏幕淡出
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeOut(transitionTime / 2);
        }
        // 等待淡出完成
        yield return new WaitForSeconds(transitionTime / 2);

        // 执行传送 (在黑屏状态下完成)
        playerRoot.position = teleportTarget.position;

        // 阶段 2: 屏幕淡入
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeIn(transitionTime / 2);
        }
        // 等待淡入完成
        yield return new WaitForSeconds(transitionTime / 2);

        // ... (结束代码)
    }
}