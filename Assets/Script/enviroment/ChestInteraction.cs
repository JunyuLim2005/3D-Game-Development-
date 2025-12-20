using UnityEngine;
using TMPro;
using System.Collections;

public class SimpleChest : MonoBehaviour
{
    [Header("保存配置")]
    public string uniqueID; // ✨ 新增：在 Inspector 面板给每个宝箱起唯一名字

    [Header("基础配置")]
    public Animator chestAnimator;
    public AudioSource chestAudioSource;
    public ParticleSystem openEffectParticle;
    public string playerTag = "Player";
    public float interactRange = 2f;
    public float destroyDelay = 5f;

    [Header("奖励配置")]
    public int minCoin = 50;
    public int maxCoin = 200;

    private bool isPlayerInRange;
    private bool isOpened;
    private GameObject playerObject;

    private void Awake()
    {
        if (chestAnimator == null) chestAnimator = GetComponent<Animator>();
        if (chestAudioSource == null) chestAudioSource = GetComponent<AudioSource>();
    }

    // ✨ 新增：Start 时检查单例进度
    private void Start()
    {
        if (GameProgressManager.Instance != null && GameProgressManager.Instance.HasBeenTaken(uniqueID))
        {
            // 如果单例记录拿过了，直接销毁，不给玩家第二次机会
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (isPlayerInRange && !isOpened && Input.GetKeyDown(KeyCode.F))
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        isOpened = true;

        // ✨ 新增：向单例记录该 ID 已被领取
        if (GameProgressManager.Instance != null && !string.IsNullOrEmpty(uniqueID))
        {
            GameProgressManager.Instance.Record(uniqueID);
        }

        GetComponent<Collider>().enabled = false;

        if (playerObject != null)
        {
            PlayerStats playerStats = playerObject.GetComponentInChildren<PlayerStats>();
            if (playerStats != null)
            {
                int coinAmount = Random.Range(minCoin, maxCoin);
                playerStats.currentMoney += coinAmount;
                Debug.Log($"宝箱开启！获得金币: {coinAmount}，当前总金币: {playerStats.currentMoney}");
            }
        }

        if (chestAnimator != null)
            chestAnimator.SetTrigger("OpenChest");

        if (chestAudioSource != null && chestAudioSource.clip != null)
        {
            chestAudioSource.Play();
        }

        if (openEffectParticle != null)
        {
            openEffectParticle.Play();
        }

        Invoke(nameof(DestroyChest), destroyDelay);
    }

    private void DestroyChest()
    {
        Destroy(gameObject);
    }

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

            if (inRange)
            {
                playerObject = other.gameObject;
            }
            else if (playerObject == other.gameObject)
            {
                playerObject = null;
            }
        }
    }
}