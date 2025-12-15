using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    [Header("运动设置")]
    public float rotateSpeed = 50f;      // 旋转速度
    public float floatAmplitude = 0.5f;  // 浮动高度（上下移动的距离）
    public float floatFrequency = 1f;    // 浮动频率（上下移动的快慢）

    private Vector3 startPos;

    private void Start()
    {
        // 记录初始位置，作为浮动的中心点
        startPos = transform.position;
    }

    private void Update()
    {
        // 1. 自转逻辑 (绕Y轴旋转)
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        // 2. 悬浮逻辑 (使用 Sin 函数实现平滑的上下呼吸运动)
        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;

        // 更新位置 (保持X和Z不变，只改变Y)
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}