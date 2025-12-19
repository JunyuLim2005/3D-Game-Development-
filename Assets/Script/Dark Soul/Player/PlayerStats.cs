using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerStats : CharacterStats
{
    public static int staticlvl = 1;
    public int lvl;
    public int strength;
    public int currentMoney;
    public int currentDmg;
    public TMP_Text CoinText;
    public int maxHealthGem = 0;
    public int strengthGem = 0;
    public static Vector3 position;

    public HealthBar healthBar;
    AnimatorHandler animatorHandler;

    //level pop up
    [SerializeField] private PlayerLevelPopUp levelPopUp;

    //respawn mark
    public static bool needRespawn = false;

    private void Awake()
    {
        if (needRespawn)
        {
            transform.position = position - new Vector3(0,0,-1); needRespawn = false;
        }
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
        healthBar = FindAnyObjectByType<HealthBar>();

    }
    private void Start()
    {
        UpgradeStatByLvl();
        currentMoney = 0;

        if(needRespawn)
        {
            Respawn();
            needRespawn = false;
        }
    }

    public void UpgradeStatByLvl()
    {
        lvl = staticlvl;
        maxHealth = lvl * 100 + maxHealthGem * 20;
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        strength = lvl * 10 + strengthGem * 10;
    }

    public void calCurrentDmg(int dmg)
    {
        currentDmg = dmg;
    }

    public void AddCurrentMoney(int addON)
    {
        currentMoney += addON;
    }

    public void SetCurrentHealth(int damage)
    {
        currentHealth = currentHealth - damage;
        healthBar.SetCurrentHealth(currentHealth); //healthBar no signal; 
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        SetCurrentHealth(damage);
        animatorHandler.PlayTargetAnimation("Damage", true);
        

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animatorHandler.PlayTargetAnimation("Death", true);
            isDead = true;
            currentMoney = 0;
            position = GameObject.FindGameObjectWithTag("CampFire").transform.position;

            if (isDead)
            {
                if (BlackOutTransition.Instance != null)
                {
                    BlackOutTransition.Instance.StartBlackOut();
                }
                else
                {
                    SceneManager.LoadScene("Defeat");
                }
            }
        }

        
    }

    public void LvlUpUpdate(int lvlupCoin)
    {
        staticlvl++;
        UpgradeStatByLvl();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        currentMoney -= lvlupCoin;

        if (levelPopUp != null)
        {
            levelPopUp.ShowLevelUp();
        }
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
        isDead = false;
        healthBar.SetCurrentHealth(currentHealth);
        gameObject.transform.position = GameObject.FindGameObjectWithTag("CampFire").transform.position;
        Debug.Log("CampFire Position");

    }

}