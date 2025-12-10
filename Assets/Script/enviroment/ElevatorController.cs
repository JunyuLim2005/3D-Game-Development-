using UnityEngine;

public class ElevatorController : MonoBehaviour
{
    [Header("电梯配置")]
    public Transform topPoint;          // 上升目标点
    public Transform bottomPoint;       // 下降目标点
    public float moveSpeed = 5f;        // 适配远距离的速度
    public string playerTag = "Player";
    public float coolDownTime = 1f;     // 冷却时间缩短，减少等待

    [Header("精度配置（适配大距离）")]
    public float positionCheckThreshold = 2f;
    public float stopThreshold = 0.5f;

    [Header("上升触发优化（关键）")]
    public float exitTriggerThreshold = 1.0f; // 离开触发区的判定阈值（越小越灵敏）
    private Vector3 lastPlayerPos;            // 记录玩家上一帧位置

    // 电梯状态
    private enum ElevatorState { Idle, MovingUp, MovingDown }
    private ElevatorState currentState = ElevatorState.Idle;
    private Vector3 targetPosition;
    private float coolDownTimer;
    private GameObject playerOnElevator;
    private float moveStartTime;
    public float maxMoveTime = 60f;

    // 音效配置
    [Header("音效配置")]
    public AudioClip elevatorMoveClip;
    private AudioSource audioSource;

    private void Start()
    {
        // 强制校准初始位置，避免浮点误差
        transform.position = topPoint.position;
        targetPosition = topPoint.position;
        // 初始化音效
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 0.7f;
    }

    private void Update()
    {
        if (coolDownTimer > 0) coolDownTimer -= Time.deltaTime;
        MoveElevator();
    }

    // 电梯移动逻辑（保留最大时间保护）
    private void MoveElevator()
    {
        if (currentState == ElevatorState.Idle)
        {
            if (audioSource.isPlaying) audioSource.Stop();
            return;
        }

        // 播放移动音效
        if (!audioSource.isPlaying && elevatorMoveClip != null)
        {
            audioSource.clip = elevatorMoveClip;
            audioSource.Play();
        }

        // 最大移动时间保护
        if (moveStartTime == 0) moveStartTime = Time.time;
        if (Time.time - moveStartTime > maxMoveTime)
        {
            StopElevator();
            moveStartTime = 0;
            return;
        }

        // 平滑移动
        Vector3 moveStep = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        transform.position = moveStep;

        // 到达目标停止
        if (Vector3.Distance(transform.position, targetPosition) < stopThreshold)
        {
            transform.position = targetPosition;
            currentState = ElevatorState.Idle;
            moveStartTime = 0;
            // 解除玩家父子关系
            if (playerOnElevator != null)
            {
                playerOnElevator.transform.SetParent(null);
                playerOnElevator = null;
            }
        }
    }

    // 玩家进入触发区：秒下降（逻辑不变）
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("检测到物体进入触发区：" + other.gameObject.name);
        if (other.CompareTag(playerTag) && coolDownTimer <= 0)
        {
            Debug.Log("触发者是玩家，电梯准备下降");
            coolDownTimer = coolDownTime;
            // 只有电梯在顶部且空闲时才下降
            if (currentState == ElevatorState.Idle && IsAtTarget(topPoint.position))
            {
                targetPosition = bottomPoint.position;
                currentState = ElevatorState.MovingDown;
                moveStartTime = 0;
                // 绑定玩家到电梯，防止打滑
                playerOnElevator = other.gameObject;
                playerOnElevator.transform.SetParent(transform);
                // 记录玩家初始位置
                lastPlayerPos = other.transform.position;
            }
        }
    }

    // 核心优化：玩家离开触发区（灵敏判定，无需完全走出）
    private void OnTriggerStay(Collider other)
    {
        // 只检测玩家，且电梯在底部时生效
        if (!other.CompareTag(playerTag) || !IsAtTarget(bottomPoint.position) || currentState != ElevatorState.Idle)
            return;

        // 计算玩家与触发区中心的距离
        float distanceToTrigger = Vector3.Distance(other.transform.position, transform.position);
        // 玩家离开触发区核心范围（阈值内），就触发上升
        if (distanceToTrigger > exitTriggerThreshold && coolDownTimer <= 0)
        {
            Debug.Log("玩家离开核心区，电梯准备上升");
            coolDownTimer = coolDownTime;
            targetPosition = topPoint.position;
            currentState = ElevatorState.MovingUp;
            moveStartTime = 0;
            // 解除玩家父子关系
            if (playerOnElevator == other.gameObject)
            {
                playerOnElevator.transform.SetParent(null);
                playerOnElevator = null;
            }
        }
    }

    // 近似位置判定（适配大距离）
    private bool IsAtTarget(Vector3 target)
    {
        return Vector3.Distance(transform.position, target) < positionCheckThreshold;
    }

    // 强制停止电梯
    public void StopElevator()
    {
        currentState = ElevatorState.Idle;
        if (audioSource.isPlaying) audioSource.Stop();
        if (playerOnElevator != null)
        {
            playerOnElevator.transform.SetParent(null);
            playerOnElevator = null;
        }
    }

    // 重置电梯（可选调用）
    private void ResetTrap()
    {
        currentState = ElevatorState.Idle;
        targetPosition = topPoint.position;
        transform.position = topPoint.position;
        coolDownTimer = 0;
    }
}