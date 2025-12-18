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
    private float baseIntensity = 2f;

    void Start()
    {
        startPos = transform.position;
        gemMat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        // 1. 绕 Z 轴旋转
        // 使用 Space.Self 让它绕模型自身的轴转，如果你想绕世界坐标转，可以改用 Space.World
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime, Space.Self);

        // 2. 上下浮动 (让它看起来更灵动)
        if (useFloat)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            transform.position = new Vector3(startPos.x, newY, startPos.z);
        }

        float noise = Mathf.PingPong(Time.time * 2f, 1f);
        gemMat.SetColor("_EmissionColor", Color.white * (baseIntensity + noise));
    }
}
