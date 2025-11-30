using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DoorOpen : MonoBehaviour
{

    public string triggerName;     // 动画 Trigger 名称，例如 "Open" 或 "Close"
    public Animator anim;

    bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return; // 只触发一次
        if (!other.CompareTag("Player")) return;

        triggered = true; // 标记为已触发

        anim.SetTrigger(triggerName); // 播放动画
    }
}
