using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    [SerializeField] CameraHandler cameraHandler;

    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject Ring;
    [SerializeField] private GameObject Weapon;
    [SerializeField] private GameObject Crown;
    [SerializeField] private GameObject Necklace;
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

        if (playerInventory.CheckItemName("Crown"))
        {
            if (GameObject.FindGameObjectWithTag("Crown") != null)
            {
                Crown = GameObject.FindGameObjectWithTag("Crown");
                Crown.GetComponent<RawImage>().enabled = true;
            }
        }

        if (playerInventory.CheckItemName("Ring"))
        {
            if (GameObject.FindGameObjectWithTag("Ring") != null)
            {
                Ring = GameObject.FindGameObjectWithTag("Ring");
                Ring.GetComponent<RawImage>().enabled = true;
            }
        }

        if (playerInventory.CheckItemName("Necklace"))
        {
            if (GameObject.FindGameObjectWithTag("Necklace") != null)
            {
                Necklace = GameObject.FindGameObjectWithTag("Necklace");
                Necklace.GetComponent<RawImage>().enabled = true;
            }
        }


       
        audioSource.PlayOneShot(isInventoryOpen ? openInventorySound : closeInventorySound);


    }
}
