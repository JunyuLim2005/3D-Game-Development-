using UnityEngine;
using TMPro;


public class UIUpdate : MonoBehaviour

{
    public TMP_Text displayText;
    PlayerStats stats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()

    {
        stats = FindAnyObjectByType<PlayerStats>();
        displayText.text = stats.currentMoney.ToString();

    }

    private void Update()

    {
        displayText.text = stats.currentMoney.ToString();

    }

}