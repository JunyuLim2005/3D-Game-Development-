using UnityEngine;

public class FogWallInteract : Interactable
{
    [Header("Fog Wall Settings")]
    public GameObject fogWallCollider; // 拖入那个实体的空气墙
    public Transform teleportTarget;  // 穿过门后玩家的位置（传送点）

    [Header("Animation")]
    public string animationName = "PassThroughFog"; // 穿越动画名

    public override void Interact(PlayerManager manager)
    {
        base.Interact(manager);
        PassThrough(manager);
    }

    private void PassThrough(PlayerManager manager)
    {
        // 1. 获取组件
        PlayerLocomotion playerLocomotion = manager.GetComponent<PlayerLocomotion>();
        AnimatorHandler animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();

        // 2. 玩家停止移动并播放穿过动画
        if (playerLocomotion != null)
            playerLocomotion.rigidbody.linearVelocity = Vector3.zero;

        if (animatorHandler != null)
            animatorHandler.PlayTargetAnimation(animationName, true);

        // 3. 将玩家移动到门后（或者通过动画位移）
        if (teleportTarget != null)
        {
            manager.transform.position = teleportTarget.position;
            manager.transform.rotation = teleportTarget.rotation;
        }

        // 4. 关键：激活空气墙，禁止回头
        // 穿过去之后，确保 Collider 是实心的
        if (fogWallCollider != null)
        {
            fogWallCollider.GetComponent<Collider>().isTrigger = false;
        }

    }
}