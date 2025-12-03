using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AttackState { Idle, Windup, Impact, Cooldown }


public class MeeleFighter : MonoBehaviour
{
    [SerializeField] List<AttackData> attacks1;
    [SerializeField] List<AttackData> attacks2;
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
    int combo1Count = 0;
    int combo2Count = 0;


    private void Start()
    {
        if (katana != null)
        {
            katanaCollider = katana.GetComponent<BoxCollider>();
            katanaCollider.enabled = false;
            katana.SetActive(false);
        }
    }

    public bool InAction { get; private set; } = false;
    public void TryToAttack(int num)
    {
        if (!InAction)
        {
            if(staminaController != null && !staminaController.ConsumeAttackStamina())
            {
                Debug.Log("Not enough stamina to attack");
                return;
            }

            StartCoroutine(Attack1());
        }
        else if( attackState  == AttackState.Impact || attackState == AttackState.Cooldown)
        {
            doCombo = true;
        }
    }

    IEnumerator Attack1()
    {
        InAction = true;
        attackState = AttackState.Windup;

        animator.CrossFade(attacks1[combo1Count].AnimName, 0.2f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        float timer = 0f;

        while (timer <= animState.length)
        {
            timer += Time.deltaTime;
            float normalizeTime = timer / animState.length;

            if (attackState == AttackState.Windup)
            {
                if (normalizeTime >= attacks1[combo1Count].ImpactStartTime)
                {
                    attackState = AttackState.Impact;
                    //Enable Collider'
                    katanaCollider.enabled = true;

                }
            }
            else if (attackState == AttackState.Impact)
            {
                if (normalizeTime >= attacks1[combo1Count].ImpactEndTime)
                {
                    attackState = AttackState.Cooldown;
                    katanaCollider.enabled = false;
                }
            }
            else if (attackState == AttackState.Cooldown)
            {
                if (doCombo)
                {
                    doCombo = false;
                    combo1Count = (combo1Count + 1) % attacks1.Count;
                    if(staminaController != null && !staminaController.ConsumeAttackStamina())
                    {
                        Debug.Log("Not enough attack to combo");

                    }
                    else
                    {
                        StartCoroutine(Attack1());
                        yield break;
                    }

                    
                }
            }


            yield return null;
        }


        attackState = AttackState.Idle;
        combo1Count = 0;
        InAction = false;
        katana.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Weapon" && !InAction)
        {
            StartCoroutine(PlayHitReaction());

        }
    }

    IEnumerator PlayHitReaction()
    {
        InAction = true;
        animator.CrossFade("Katana Impact", 0.1f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        yield return new WaitForSeconds(animState.length * 0.3f);

        InAction = false;
    }


}
