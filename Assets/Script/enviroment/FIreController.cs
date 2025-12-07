using UnityEngine;

public class FireController : MonoBehaviour
{
    [Header("全局配置（所有火把共用）")]
    public string triggerZoneTag = "TorchTrigger"; // 触发区Tag
    public string torchTag = "Torch"; // 火把Tag
    public string playerTag = "Player"; // 玩家Tag

    [Header("单火把参数")]
    public Light torchLight; // 拖拽当前火把的Point Light
    public ParticleSystem torchParticle; // 拖拽当前火把的粒子系统
    public float lightIntensity = 2.5f; // 光效亮度
    public float lightRange = 6f; // 光照范围
    public float particleEmissionRate = 50f; // 粒子发射率

    private bool isTorchOn = false; // 单个火把是否已点亮
    private static bool isAllTorchTriggered = false; // 全局标记：是否已触发（避免重复点亮）

    private void Awake()
    {
        // 初始化：单个火把默认熄灭
        if (torchLight != null)
        {
            torchLight.enabled = false;
            torchLight.intensity = 0;
            torchLight.range = lightRange;
        }

        if (torchParticle != null)
        {
            torchParticle.Stop();
            var emission = torchParticle.emission;
            emission.rateOverTime = 0;
        }
    }

    // 检测角色进入任意触发区（所有触发区共用此逻辑）
    private void OnTriggerEnter(Collider other)
    {
        // 仅当：角色进入+触发区Tag匹配+未全局触发 → 点亮所有火把
        if (other.CompareTag(playerTag) && gameObject.CompareTag(triggerZoneTag) && !isAllTorchTriggered)
        {
            isAllTorchTriggered = true; // 全局锁定，避免重复触发
            LightUpAllTorches(); // 批量点亮所有火把
        }
    }

    // 核心：批量点亮所有同Tag火把
    private void LightUpAllTorches()
    {
        // 找到场景中所有Torch标签的火把
        GameObject[] allTorches = GameObject.FindGameObjectsWithTag(torchTag);
        foreach (GameObject torch in allTorches)
        {
            // 获取每个火把的FireController脚本，执行点亮
            FireController torchController = torch.GetComponent<FireController>();
            if (torchController != null && !torchController.isTorchOn)
            {
                torchController.LightUpSingleTorch();
            }
        }
        Debug.Log($"已点亮 {allTorches.Length} 个火把！");
    }

    // 点亮单个火把的逻辑（供批量调用）
    public void LightUpSingleTorch()
    {
        isTorchOn = true;

        // 1. 点亮当前火把的光效
        if (torchLight != null)
        {
            torchLight.enabled = true;
            torchLight.intensity = lightIntensity;
            torchLight.range = lightRange;
        }

        // 2. 激活当前火把的粒子
        if (torchParticle != null)
        {
            var emission = torchParticle.emission;
            emission.rateOverTime = particleEmissionRate;
            torchParticle.Stop();
            torchParticle.Clear();
            torchParticle.Play();
        }

        // 3. 禁用当前火把的触发区（可选，若每个火把都有独立触发区）
        Collider triggerCollider = GetComponent<Collider>();
        if (triggerCollider != null)
            triggerCollider.enabled = false;
    }

    // 重置所有火把（测试用）
    public void ResetAllTorches()
    {
        isAllTorchTriggered = false;
        GameObject[] allTorches = GameObject.FindGameObjectsWithTag(torchTag);
        foreach (GameObject torch in allTorches)
        {
            FireController torchController = torch.GetComponent<FireController>();
            if (torchController != null)
            {
                torchController.isTorchOn = false;
                // 熄灭光效
                if (torchController.torchLight != null)
                {
                    torchController.torchLight.enabled = false;
                    torchController.torchLight.intensity = 0;
                }
                // 停止粒子
                if (torchController.torchParticle != null)
                {
                    var emission = torchController.torchParticle.emission;
                    emission.rateOverTime = 0;
                    torchController.torchParticle.Stop();
                }
                // 启用触发区
                Collider triggerCollider = torch.GetComponent<Collider>();
                if (triggerCollider != null)
                    triggerCollider.enabled = true;
            }
        }
    }
}