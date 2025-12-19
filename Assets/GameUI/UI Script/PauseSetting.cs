using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseSetting : MonoBehaviour
{
    private static PauseSetting instance;
    private bool isPause = false;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) 
        {
            TogglePause();
        }   
    }

    void TogglePause()
    {
        isPause = !isPause; 

        if (isPause)
        {
            
            SceneManager.LoadScene(4, LoadSceneMode.Additive);
            Time.timeScale = 0.0f;
        }
        else
        {
           
            SceneManager.UnloadSceneAsync(4);
            Time.timeScale = 1.0f;
        }
    }
}
