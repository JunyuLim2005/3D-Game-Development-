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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
            
            SceneManager.LoadScene(4);
        }
        else
        {
           
            SceneManager.LoadScene(6);
        }
    }
}
