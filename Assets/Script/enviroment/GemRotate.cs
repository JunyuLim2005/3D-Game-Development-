using UnityEngine;

public class GemRotate : MonoBehaviour
{
    [Header("旋转设置")]
    public float rotateSpeed = 100f;

    [Header("浮动设置")]
    public bool useFloat = true;
    public float floatAmplitude = 0.15f;
    public float floatFrequency = 1.5f;

    private Vector3 startPos;
    private Material gemMat;
    private Color baseColor; // 用于存储宝石原本的颜色

    [Header("发光设置")]
    public float baseIntensity = 2f;
    public float pulseSpeed = 2f;

    void Start()
    {
        startPos = transform.position;
        gemMat = GetComponent<Renderer>().material;

        // 【关键点 1】获取材质原本的颜色（Base Color 或主颜色）
        // 如果是 URP 材质，属性名通常是 "_BaseColor"
        if (gemMat.HasProperty("_BaseColor"))
        {
            baseColor = gemMat.GetColor("_BaseColor");
        }
        else
        {
            baseColor = gemMat.color; // 备选方案
        }

        // 启用自发光关键字（有些材质默认不开启，需要代码激活）
        gemMat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        // 1. 绕 Z 轴旋转
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime, Space.Self);

        // 2. 上下浮动
        if (useFloat)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            transform.position = new Vector3(startPos.x, newY, startPos.z);
        }

        // 3. 【关键点 2】在原本颜色的基础上计算发光
        float noise = Mathf.PingPong(Time.time * pulseSpeed, 1f);

        // 我们用 baseColor 乘以强度，这样发出的光就是宝石本身的颜色
        Color finalEmissionColor = baseColor * (baseIntensity + noise);

        gemMat.SetColor("_EmissionColor", finalEmissionColor);
    }
}