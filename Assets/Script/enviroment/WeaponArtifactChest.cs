using UnityEngine;
using TMPro;
using System.Collections;

public class ArtifactChest : MonoBehaviour
{
    [Header("Weapon Configuration")]
    public WeaponItem weapon; // 要拾取的武器资源

    [Header("Base Configuration")]
    public Animator chestAnimator;
    public AudioSource chestAudioSource;
    public ParticleSystem openEffectParticle;
    public string playerTag = "Player";
    public float interactRange = 2f;
    public float destroyDelay = 5f;

    [Header("UI Prompt")]
    public TMP_Text doorHintText; // 使用你之前的 TMP 提示 UI
    public float hintDisplayTime = 2f;

    private bool isPlayerInRange;
    private bool isOpened;
    private GameObject playerObject;
    private Coroutine hideHintCoroutine;

    private void Awake()
    {
        if (chestAnimator == null) chestAnimator = GetComponent<Animator>();
        if (chestAudioSource == null) chestAudioSource = GetComponent<AudioSource>();

        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false); // 初始隐藏 UI
    }

    private void Update()
    {
        // 玩家在范围内 + 未打开 + 按下 F
        if (isPlayerInRange && !isOpened && Input.GetKeyDown(KeyCode.F))
        {
            OpenArtifactChest();
        }
    }

    private void OpenArtifactChest()
    {
        isOpened = true;
        GetComponent<Collider>().enabled = false;

        if (playerObject != null)
        {
            // --- 合并 WeaponPickUp 的核心逻辑 ---
            PlayerManager manager = playerObject.GetComponent<PlayerManager>();
            if (manager != null)
            {
                PlayerInventory playerInventory = manager.GetComponent<PlayerInventory>();
                PlayerLocomotion playerLocomotion = manager.GetComponent<PlayerLocomotion>();
                AnimatorHandler animatorHandler = manager.GetComponentInChildren<AnimatorHandler>();

                // 1. 玩家停下并播放拾取动画
                if (playerLocomotion != null)
                    playerLocomotion.rigidbody.linearVelocity = Vector3.zero;

                if (animatorHandler != null)
                    animatorHandler.PlayTargetAnimation("PickUp", true);

                // 2. 将武器加入背包
                if (playerInventory != null)
                {
                    playerInventory.weaponsInventory.Add(weapon);
                    // 显示获得神器的英文提示
                    ShowHint($"Acquired Artifact: {weapon.itemName}");
                }
            }
        }

        // --- 保留宝箱表现逻辑 ---
        if (chestAnimator != null)
            chestAnimator.SetTrigger("OpenChest");

        if (chestAudioSource != null)
            chestAudioSource.Play();

        if (openEffectParticle != null)
            openEffectParticle.Play();

        // 延迟销毁
        Invoke(nameof(DestroyChest), destroyDelay);
    }

    private void ShowHint(string message)
    {
        if (doorHintText != null)
        {
            doorHintText.text = message;
            doorHintText.gameObject.SetActive(true);

            if (hideHintCoroutine != null)
                StopCoroutine(hideHintCoroutine);

            hideHintCoroutine = StartCoroutine(HideHintAfterSeconds(hintDisplayTime));
        }
    }

    private IEnumerator HideHintAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (doorHintText != null)
            doorHintText.gameObject.SetActive(false);
        hideHintCoroutine = null;
    }

    private void DestroyChest()
    {
        Destroy(gameObject);
    }

    #region Trigger Detection
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);
            if (distance <= interactRange)
            {
                isPlayerInRange = true;
                playerObject = other.gameObject;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
            playerObject = null;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(playerTag) && !isOpened)
        {
            float distance = Vector3.Distance(transform.position, other.transform.position);
            bool inRange = distance <= interactRange;
            isPlayerInRange = inRange;
            if (inRange) playerObject = other.gameObject;
            else if (playerObject == other.gameObject) playerObject = null;
        }
    }
    #endregion
}