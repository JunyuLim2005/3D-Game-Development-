using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework.Internal.Execution;
using NUnit.Framework;

public enum AttackState { Idle,Windup, Impact, Cooldown }


public class MeeleFighter : MonoBehaviour
{
    [SerializeField] List<AttackData> attacks;
    [SerializeField] GameObject katana;

    BoxCollider katanaCollider;

    Animator animator;

    StaminaController staminaController;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        staminaController = GetComponent<StaminaController>();
    }

    AttackState attackState;
    bool doCombo;
    int comboCount = 0;


    private void Start()
    {
        if(katana!= null)
        {
            katanaCollider = katana.GetComponent<BoxCollider>();
            katanaCollider.enabled = false;
        }
    }

    public bool InAction { get; private set; } = false;
    public void TryToAttack()
    {
        if (!InAction)
        {
            if(staminaController != null && !staminaController.ConsumeAttackStamina())
            {
                Debug.Log("Not enough stamina to attack");
                return;
            }

            StartCoroutine(Attack());
        }
        else if( attackState  == AttackState.Impact || attackState == AttackState.Cooldown)
        {
            doCombo = true;
        }
    }

    IEnumerator Attack()
    {
        InAction = true;
        attackState = AttackState.Windup;


        animator.CrossFade(attacks[comboCount].AnimName, 0.2f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        float timer = 0f;

        while(timer<= animState.length)
        {
            timer += Time.deltaTime;
            float normalizeTime = timer / animState.length;

            if(attackState == AttackState.Windup)
            {
                if(normalizeTime >= attacks[comboCount].ImpactStartTime)
                {
                    attackState = AttackState.Impact;
                    //Enable Collider'
                    katanaCollider.enabled = true;

                }
            }
            else if(attackState == AttackState.Impact)
            {
                if(normalizeTime >= attacks[comboCount].ImpactEndTime)
                {
                    attackState = AttackState.Cooldown;
                    katanaCollider.enabled = false;
                }
            }else if(attackState == AttackState.Cooldown)
            {
                if (doCombo)
                {
                    doCombo = false;
                    comboCount = (comboCount + 1) % attacks.Count;
                    if(staminaController != null && !staminaController.ConsumeAttackStamina())
                    {
                        Debug.Log("Not enough attack to combo");

                    }
                    else
                    {
                        StartCoroutine(Attack());
                        yield break;
                    }

                    
                }
            }


            yield return null;
        }


        attackState = AttackState.Idle;
        comboCount = 0;
        InAction = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Weapon" && !InAction)
        {
            Debug.Log("Character was hit" + comboCount);
            StartCoroutine(PlayHitReaction());

        }
    }

    IEnumerator PlayHitReaction()
    {
        InAction = true;
        animator.CrossFade("Katana Impact", 0.1f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        yield return new WaitForSeconds(animState.length * 0.3f );

        InAction = false;
    }
}
