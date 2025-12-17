using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [SerializeField] CameraHandler cameraHandler;

    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.I;

    private bool isInventoryOpen = false;

    [SerializeField] private AudioClip openInventorySound;
    [SerializeField] private AudioClip closeInventorySound;
    private AudioSource audioSource;

    PlayerInventory playerInventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
        audioSource = gameObject.AddComponent<AudioSource>();

        if(inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            isInventoryOpen = false;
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

        playerInventory.CheckItemName("Crown");
        playerInventory.CheckItemName("Ring");
        playerInventory.CheckItemName("Necklace");


       
        audioSource.PlayOneShot(isInventoryOpen ? openInventorySound : closeInventorySound);


    }
}
