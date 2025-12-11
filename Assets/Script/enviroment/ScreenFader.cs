using UnityEngine;
using UnityEngine.UI; 
using System.Collections;

public class ScreenFader : MonoBehaviour
{
   
    public static ScreenFader Instance;

    
    public Image faderImage;

    private void Awake()
    {
        // 实现单例模式，确保只有一个实例
        if (Instance == null)
        {
            Instance = this;
            // 可选：如果希望跨场景存在，使用 DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ----------------------------------------------------
    // 1. 淡出（屏幕变黑）
    // ----------------------------------------------------
    public void FadeOut(float duration)
    {
        StartCoroutine(Fade(1f, duration)); // 目标Alpha为 1 (完全不透明)
    }

    // ----------------------------------------------------
    // 2. 淡入（屏幕变亮）
    // ----------------------------------------------------
    public void FadeIn(float duration)
    {
        StartCoroutine(Fade(0f, duration)); // 目标Alpha为 0 (完全透明)
    }


    // 核心协程：执行淡入淡出
    private IEnumerator Fade(float targetAlpha, float duration)
    {
        // 确保 Image 组件已连接
        if (faderImage == null)
        {
            Debug.LogError("Fader Image 未连接！请在 Inspector 中拖拽。", this);
            yield break;
        }

        float timer = 0f;
        Color currentColor = faderImage.color;
        float startAlpha = currentColor.a;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, timer / duration);

            // 更新 Image 的颜色，只改变 Alpha 值
            faderImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);

            yield return null; // 等待下一帧
        }

        // 确保最终 Alpha 值准确无误 (0 或 1)
        faderImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, targetAlpha);
    }
}