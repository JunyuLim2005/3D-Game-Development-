using UnityEngine;
using TMPro; // 必须引用这个命名空间才能使用 TextMeshPro

public class SimpleFPSCounter : MonoBehaviour
{
    // 类型改成了 TextMeshProUGUI，这样你就能拖进去了
    public TextMeshProUGUI fpsText;

    private float deltaTime = 0.0f;

    void Update()
    {
        // 帧率计算逻辑
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;

        // 更新 UI 显示
        if (fpsText != null)
        {
            fpsText.text = string.Format("{0:0.} FPS", fps);

            // 颜色反馈逻辑
            if (fps >= 50) fpsText.color = Color.green;
            else if (fps >= 30) fpsText.color = Color.yellow;
            else fpsText.color = Color.red;
        }
    }
}