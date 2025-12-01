using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [SerializeField] CameraController cameraController;

    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.I;

    private bool isInventoryOpen = false;

    [SerializeField] private AudioClip openInventorySound;
    [SerializeField] private AudioClip closeInventorySound;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        if(inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            isInventoryOpen = false;
        }

        if(cameraController != null)
        {
            cameraController.setCursorLocked(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyUp(toggleKey)) 
        {
            ToggleInventory();
        }
        
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryPanel.SetActive(isInventoryOpen);

        if(cameraController != null)
        {
            cameraController.setCursorLocked(!isInventoryOpen ? true : false);
        }

       
        audioSource.PlayOneShot(isInventoryOpen ? openInventorySound : closeInventorySound);


    }
}
