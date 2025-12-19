using UnityEngine;
using UnityEngine.Rendering; // 必须引用这个命名空间

public class VolumeTrigger : MonoBehaviour
{
    [Header("设置")]
    public Volume targetVolume;    // 拖入你设置好的那个 Volume 物体

    private void Awake()
    {
        // 一开始确保它是关闭的
        if (targetVolume != null)
        {
            targetVolume.enabled = false;
            targetVolume.weight = 0f; // 双重保险，确保没权重
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 只有玩家进入时触发
        if (other.CompareTag("Player"))
        {
            if (targetVolume != null)
            {
                // 1. 激活组件
                targetVolume.enabled = true;

                // 2. 瞬间开启权重
                targetVolume.weight = 1f;

                Debug.Log("玩家进入区域，Volume 效果已永久激活！");

                // 3. 可选：如果你希望这个脚本以后再也不运行（省性能），可以把自己销毁
                // Destroy(this); 
            }
        }
    }
}