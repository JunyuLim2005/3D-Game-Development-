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

    private float sceneTransitionDelay = 0.5f;
    private AudioSource audioSource;

    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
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
        PlayerStats.needRespawn = true;
        Time.timeScale = 1f;
        LoadSceneWithAudio(3);

    }


    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        LoadSceneWithAudio(1);
    }

    private void LoadSceneWithAudio(int sceneIndex)
    {
        PlayButtonSound();
        StartCoroutine(LoadSceneCoroutine(sceneIndex));
    }

    private void PlayButtonSound()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }

    private IEnumerator LoadSceneCoroutine(int sceneIndex)
    {
    
        yield return new WaitForSeconds(sceneTransitionDelay);

        SceneManager.LoadScene(sceneIndex);
    }
}
