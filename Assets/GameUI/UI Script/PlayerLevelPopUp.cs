using UnityEngine;

public class PlayerLevelPopUp : MonoBehaviour
{
    [SerializeField] private GameObject levelUpCanvas;
    [SerializeField] private float displayDuration = 2.0f;

    public void ShowLevelUp()
    {
        if(levelUpCanvas != null)
        {
            levelUpCanvas.SetActive(true) ;
            Invoke("HideLevelUp", displayDuration);
        }
    }

    private void HideLevelUp()
    {
        if(levelUpCanvas != null) 
        { 
        
            levelUpCanvas.SetActive(false) ;
        }
    }
}
