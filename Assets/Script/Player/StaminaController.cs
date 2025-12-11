using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    private float maxStamina = 100.0f;
    private float currentStamina;

    private float sprintCostPerSecond = 20.0f;
    private float attackStaminaCost = 25.0f;

    [SerializeField] private float staminaRecoveryTime = 30.0f;
    [SerializeField] private float recoveryDelay = 2.0f;

    [SerializeField] private RawImage StaminaBar;
    private RectTransform StaminaBarRect;
    private float originalWidth;
    private float LastConsumeTime = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStamina = maxStamina;
        if(StaminaBar != null )
        {
            StaminaBarRect = StaminaBar.GetComponent<RectTransform>();
            if( StaminaBarRect != null )
            {
                originalWidth = StaminaBarRect.sizeDelta.x;
            }
        }

        UpdateStaminaUI();
    }

    // Update is called once per frame
    void Update()
    {
        LastConsumeTime += Time.deltaTime;
        if(LastConsumeTime >= recoveryDelay && currentStamina < maxStamina)
        {
            RegenerationStamina();
        }
    }

    private void RegenerationStamina()
    {
        currentStamina += staminaRecoveryTime * Time.deltaTime;
        if (currentStamina > maxStamina)
        {
            currentStamina = maxStamina;
        }
        UpdateStaminaUI();
    }

    public bool ConsumeStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;   
            if(currentStamina < 0)
            {
                currentStamina = 0;
            }
            LastConsumeTime = 0.0f;

            UpdateStaminaUI();
            return true;
        }
        return false;
    }

    public bool HasEnoughStamina(float amount)
    {
        return currentStamina >= amount;    
    }

    public bool ConsumeSprintStamina()
    {
        float sprintCost = sprintCostPerSecond * Time.deltaTime;
        return ConsumeStamina(sprintCost);
    }

    public bool ConsumeAttackStamina()
    {
        return ConsumeStamina(attackStaminaCost);
    }

    private void UpdateStaminaUI()
    {
        if(StaminaBarRect != null)
        {
            float percentage = currentStamina / maxStamina;
            Vector2 newsize = StaminaBarRect.sizeDelta;
            newsize.x = originalWidth * percentage;
            StaminaBarRect.sizeDelta = newsize;
        }
    }
}
