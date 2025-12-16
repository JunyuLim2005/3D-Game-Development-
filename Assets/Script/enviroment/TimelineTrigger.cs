using UnityEngine;
using UnityEngine.Playables; // ⚠️ 必须引用这个，否则找不到 PlayableDirector

public class TimelineTrigger : MonoBehaviour
{
    [Header("配置")]
    public PlayableDirector timelineToPlay; // 拖入挂着 Timeline 的那个物体
    public string playerTag = "Player";     // 玩家的 Tag
    public bool playOnce = true;            // 是否只播放一次（CG通常只看一次）

    [Header("控制（可选）")]
    public GameObject playerUI;             // 如果需要在CG时隐藏血条/UI，拖进来

    private bool hasPlayed = false;

    private void OnTriggerEnter(Collider other)
    {
        // 检测是不是玩家进入了区域
        if (other.CompareTag(playerTag))
        {
            // 如果设定了只播放一次，且已经播放过，就直接返回
            if (playOnce && hasPlayed) return;

            PlayCG();
        }
    }

    void PlayCG()
    {
        if (timelineToPlay != null)
        {
            timelineToPlay.Play(); // ▶️ 开始播放 Timeline
            hasPlayed = true;

            // 如果你想在播放时隐藏 UI
            if (playerUI != null) playerUI.SetActive(false);

            // 💡 进阶：如果你想播放完把这个触发器删掉
            // Destroy(gameObject); 
        }
    }
}