using UnityEngine;

public class DungeonRainStopTrigger : MonoBehaviour
{
    [Header("配置")]
    public string playerTag = "Player"; // 玩家标签
    public string rainSystemTag = "RainSystem"; // 下雨粒子的Tag
    private bool isRainStopped = false; // 标记是否已关闭下雨（避免重复操作）
    private ParticleSystem rainParticle; // 下雨粒子系统引用

    private void Awake()
    {
        // 提前找到场景中的下雨粒子系统（仅找第一个，若有多个可遍历）
        GameObject rainObj = GameObject.FindGameObjectWithTag(rainSystemTag);
        if (rainObj != null)
        {
            rainParticle = rainObj.GetComponent<ParticleSystem>();
        }
        else
        {
            Debug.LogWarning("未找到Tag为" + rainSystemTag + "的下雨粒子系统！");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 仅当：检测到玩家 + 未关闭下雨 + 找到下雨粒子 → 关闭下雨
        if (other.CompareTag(playerTag) && !isRainStopped && rainParticle != null)
        {
            StopRain();
        }
    }


    private void StopRain()
    {
        isRainStopped = true; // 标记已关闭，避免重复触发

        // 方式1：完全停止粒子（推荐，彻底无雨）
        rainParticle.Stop(); // 停止播放
        var emission = rainParticle.emission;
        emission.rateOverTime = 0; // 关闭粒子发射

        // 方式2：直接禁用粒子所在的GameObject（简单粗暴，适合不需要恢复的场景）
        // rainParticle.gameObject.SetActive(false);

        Debug.Log("进入地牢，下雨系统已关闭！");

        // 可选：禁用触发区（避免玩家反复进出触发）
        GetComponent<Collider>().enabled = false;
    }
}
