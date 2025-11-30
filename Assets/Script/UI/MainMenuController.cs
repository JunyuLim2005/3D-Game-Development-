using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{

    private string gameSceneName = "UI test";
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
        SceneManager.LoadScene(2);
    }

    public void ExitGame()
    {
        Debug.Log("Game quiting");
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
