using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class WeaponSlotColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TMP_Text itemText;
    [SerializeField] private GameObject weaponFullImage;
    [SerializeField] private RawImage slotImage;
    [SerializeField] private Color hoverColor = Color.white;
    [SerializeField] private Color normalColor = new Color(0.3f, 0.3f, 0.3f, 1.0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Debug.Log("Awake color");
    }

    void Start()
    {
        if(slotImage != null)
        {
            slotImage.color = normalColor;
        }

        if(weaponFullImage != null)
        {
            weaponFullImage.SetActive(false);
        }

        if(itemText != null)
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
        if(slotImage != null)
        {
            slotImage.color = hoverColor;
            Debug.Log("In");
        }

        if(weaponFullImage != null) 
        {
            weaponFullImage.SetActive(true);
        }

        if (itemText != null)
        {
            itemText.text = "Katana";
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (slotImage != null)
        {
            slotImage.color = normalColor;
            Debug.Log("Out");
        }

        if (weaponFullImage != null)
        {
            weaponFullImage.SetActive(false);
        }

        if (itemText != null)
        {
            itemText.text = "None";
        }
    }
}
