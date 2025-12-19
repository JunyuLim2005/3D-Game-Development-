using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private string game = "dungeon";
    private string setting = "SettingMenu";
    private string menu = "MainMenu";

    private float ExitTime = 0.5f;


    //audio play button
    private float sceneTransitionDelay = 0.5f;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayGame()
    {
        LoadSceneWithAudio(game);
    }

    public void BackToMenu()
    {
        LoadSceneWithAudio(menu);
    }

    public void SettingGame()
    {
        LoadSceneWithAudio(setting);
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

    public void ExitGame()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        Debug.Log("Game quiting");

        StartCoroutine(QuitDelay());
    }

    private IEnumerator QuitDelay()
    {
        yield return new WaitForSeconds(ExitTime);
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // 如果是在导出的正式游戏中运行
        Application.Quit(); 
        #endif
    }
}