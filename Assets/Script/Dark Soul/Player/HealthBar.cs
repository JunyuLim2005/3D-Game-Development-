using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;

    private void Start()
    {
        slider = GetComponent<Slider>();
    }
    public void SetMaxHealth(int maxHealth)
    {
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
    }

    public void SetCurrentHealth(int health)
    {
        slider.value = health;
        //SetColor();
    }

    public void SetColor()
    {
        if (slider.value >  slider.maxValue * 0.2f) 
        {
            slider.fillRect.GetComponent<Image>().color = Color.green;
        }else if(slider.value <= slider.maxValue * 0.2f)
        {
            slider.fillRect.GetComponent<Image>().color = Color.red;
        }
    }
}
