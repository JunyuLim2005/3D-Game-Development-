using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Audio;

public class DefeatScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] CanvasGroup blackOut;
    [SerializeField] CanvasGroup defeatText;
    [SerializeField] CanvasGroup buttonsGroup;

    [Header("Timing Settings")]
    [SerializeField] float initialDelay = 0.5f;
    [SerializeField] float textFadeDuration = 1f;
    [SerializeField] float buttonFadeDuration = 0.8f;
    [SerializeField] float delayBeforeText = 0.5f;
    [SerializeField] float delayBeforeButtons = 0.3f;
    PlayerStats playerStats;

    private string game = "dungeon";
    private string setting = "SettingMenu";
    private string menu = "MainMenu";

    private float sceneTransitionDelay = 0.5f;
    private AudioSource audioSource;

    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();

        // ✨ 新增：显示并解锁鼠标，方便玩家点击按钮
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (blackOut != null)
        {
            blackOut.alpha = 1;
        }
        if (defeatText != null)
        {
            defeatText.alpha = 0;
        }
        if (buttonsGroup != null)
        {
            buttonsGroup.alpha = 0;
            buttonsGroup.interactable = false;
        }

        StartCoroutine(PlayDefeatSequence());
    }

    IEnumerator PlayDefeatSequence()
    {
        yield return new WaitForSeconds(initialDelay);
        yield return new WaitForSeconds(delayBeforeText);
        yield return StartCoroutine(FadeIn(defeatText, textFadeDuration));
        yield return new WaitForSeconds(delayBeforeButtons);
        yield return StartCoroutine(FadeIn(buttonsGroup, buttonFadeDuration));

        if (buttonsGroup != null)
        {
            buttonsGroup.interactable = true;
        }
    }

    IEnumerator FadeIn(CanvasGroup canvasGroup, float duration)
    {
        if (canvasGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    public void RestartGame()
    {
        // ✨ 新增：点击重启后隐藏并锁定鼠标
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        PlayerStats.needRespawn = true;
        Time.timeScale = 1f;
        LoadSceneWithAudio(game);
    }

    public void ReturnToMainMenu()
    {
        // ✨ 新增：返回主菜单通常需要继续显示鼠标
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 1f;
        LoadSceneWithAudio(menu);
    }

    private void LoadSceneWithAudio(string sceneName)
    {
        PlayButtonSound();
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    private void PlayButtonSound()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        yield return new WaitForSeconds(sceneTransitionDelay);
        SceneManager.LoadScene(sceneName);
    }
}