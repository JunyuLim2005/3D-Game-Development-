using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{

    private string gameSceneName = "UI test";
    private int game = 3;
    private int setting = 4;
    private int menu = 1;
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

    public void ExitGame()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        Debug.Log("Game quiting");

        StartCoroutine(QuitDelay());
    }

    private IEnumerator QuitDelay()
    {
        yield return new WaitForSeconds(ExitTime);
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
