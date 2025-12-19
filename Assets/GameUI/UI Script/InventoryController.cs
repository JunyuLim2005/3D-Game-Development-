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

    [SerializeField] private GameObject RingLogo;
    [SerializeField] private GameObject WeaponLogo;
    [SerializeField] private GameObject CrownLogo;
    [SerializeField] private GameObject NecklaceLogo;

    [SerializeField] private WeaponSlotColor weaponSlot;
    [SerializeField] private WeaponSlotColor ringSlot;
    [SerializeField] private WeaponSlotColor crownSlot;
    [SerializeField] private WeaponSlotColor necklaceSlot;

    [SerializeField] private KeyCode toggleKey = KeyCode.I;

    private bool isInventoryOpen = false;

    [SerializeField] private AudioClip openInventorySound;
    [SerializeField] private AudioClip closeInventorySound;
    private AudioSource audioSource;

    PlayerInventory playerInventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CrownLogo.SetActive(true);
        RingLogo.SetActive(true);
        NecklaceLogo.SetActive(true);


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

        weaponSlot.SetCollected(true);

        if (playerInventory.CheckItemName("Crown"))
        {
            if (GameObject.FindGameObjectWithTag("Crown") != null)
            {
                crownSlot.SetCollected(true);
                CrownLogo.SetActive(false) ;
                Crown = GameObject.FindGameObjectWithTag("Crown");
                Crown.GetComponent<RawImage>().enabled = true;
            }
        }

        if (playerInventory.CheckItemName("Ring"))
        {
            if (GameObject.FindGameObjectWithTag("Ring") != null)
            {
                ringSlot.SetCollected(true);
                RingLogo.SetActive(false);
                Ring = GameObject.FindGameObjectWithTag("Ring");
                Ring.GetComponent<RawImage>().enabled = true;
            }
        }

        if (playerInventory.CheckItemName("Necklace"))
        {
            if (GameObject.FindGameObjectWithTag("Necklace") != null)
            {
                necklaceSlot.SetCollected(true);
                NecklaceLogo.SetActive(false);
                Necklace = GameObject.FindGameObjectWithTag("Necklace");
                Necklace.GetComponent<RawImage>().enabled = true;
            }
        }


       
        audioSource.PlayOneShot(isInventoryOpen ? openInventorySound : closeInventorySound);


    }
}
