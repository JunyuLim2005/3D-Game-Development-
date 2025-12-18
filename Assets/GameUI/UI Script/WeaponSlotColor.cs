using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class WeaponSlotColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TMP_Text itemText;
    [SerializeField] private Image itemFullImage;
    [SerializeField] private RawImage slotImage;
    [SerializeField] private Color hoverColor = new Color(0.75f, 0.75f, 0.75f, 1.0f);
    [SerializeField] private Color normalColor = new Color(1.0f, 1.0f, 1.0f, 1.0f);

    //weapon name and image
    [SerializeField] private string weaponName = "None";
    [SerializeField] private Sprite itemSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Debug.Log("Awake color");
    }

    void Start()
    {
        if (slotImage != null)
        {
            slotImage.color = normalColor;
        }

        if (itemFullImage != null)
        {
            itemFullImage.gameObject.SetActive(false);
        }

        if (itemText != null)
        {
            itemText.text = "None";
        }
    }

    // Update is called once per frame
    void Update()
    {


    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (slotImage != null)
        {
            slotImage.color = hoverColor;
            Debug.Log("In");
        }

        if (itemFullImage != null && itemSprite != null)
        {
            itemFullImage.sprite = itemSprite;
            itemFullImage.gameObject.SetActive(true);

        }

        if (itemText != null)
        {
            itemText.text = weaponName;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (slotImage != null)
        {
            slotImage.color = normalColor;
            Debug.Log("Out");
        }

        if (itemFullImage != null)
        {
            itemFullImage.gameObject.SetActive(false);
        }

        if (itemText != null)
        {
            itemText.text = "";
        }
    }
}