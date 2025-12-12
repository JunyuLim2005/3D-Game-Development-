using UnityEngine;

public class BookUIToggle : MonoBehaviour
{
    public GameObject bookUI;
    private bool isBookOpen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(bookUI != null)
        {
            bookUI.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(bookUI != null)
        {
           if(Input.GetKeyDown(KeyCode.B)) 
           {
               bookUI.SetActive(true);
               isBookOpen = true;

           }

            if (Input.GetKeyUp(KeyCode.B))
            {
                bookUI.SetActive(false);
                isBookOpen = false;

            }
            

        }
    }
}
