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

    void Start()
    {
        CrownLogo.SetActive(true);
        RingLogo.SetActive(true);
        NecklaceLogo.SetActive(true);

        playerInventory = FindAnyObjectByType<PlayerInventory>();
        audioSource = gameObject.AddComponent<AudioSource>();

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            isInventoryOpen = false;
        }

        // 初始状态锁定鼠标
        UpdateCursorState(false);
    }

    void Update()
    {
        if (Input.GetKeyUp(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryPanel.SetActive(isInventoryOpen);

        // --- 核心修复：根据背包状态切换鼠标 ---
        UpdateCursorState(isInventoryOpen);

        // 物品检查逻辑保持不变
        weaponSlot.SetCollected(true);

        if (playerInventory.CheckItemName("Crown"))
        {
            if (GameObject.FindGameObjectWithTag("Crown") != null)
            {
                crownSlot.SetCollected(true);
                CrownLogo.SetActive(false);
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

    // 封装鼠标状态控制，确保逻辑清晰
    private void UpdateCursorState(bool open)
    {
        if (open)
        {
            Cursor.lockState = CursorLockMode.None; // 自由移动
            Cursor.visible = true;                // 显示鼠标
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked; // 锁定到中心
            Cursor.visible = false;                 // 隐藏鼠标
        }
    }
}