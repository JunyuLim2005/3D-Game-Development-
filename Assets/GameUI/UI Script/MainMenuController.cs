using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{

    private string gameSceneName = "UI test";
    private float ExitTime = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        SceneManager.LoadScene(3);
    }

    public void BackToMenu()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        
        SceneManager.LoadScene(1);
    }

    public void SettingGame()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        SceneManager.LoadScene(4);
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
