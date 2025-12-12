using UnityEngine;
using TMPro;
using System.Collections;

public class DoorHintManager : MonoBehaviour
{
    // 静态实例，方便 EldenRingStyleDoor.cs 随时调用
    public static DoorHintManager Instance;

    [Header("门交互提示文本")]
    public TMP_Text doorHintText;
    private Coroutine hideHintCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // 初始化时隐藏文本
            if (doorHintText != null)
                doorHintText.gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ⬇️ 公共方法：显示“无法开启”的提示 ⬇️
    public void ShowUnopenableHint(string message, float duration = 2f)
    {
        if (doorHintText == null) return;

        // 停止上一个协程，防止冲突
        if (hideHintCoroutine != null)
            StopCoroutine(hideHintCoroutine);

        // 设置文本内容并激活
        doorHintText.text = message;
        doorHintText.gameObject.SetActive(true);

        // 启动定时隐藏
        hideHintCoroutine = StartCoroutine(HideHintAfterSeconds(duration));
    }

    public void HideHintImmediately()
    {
        if (hideHintCoroutine != null)
        {
            StopCoroutine(hideHintCoroutine);
            hideHintCoroutine = null;
        }
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
    }

    IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
        hideHintCoroutine = null;
    }
}