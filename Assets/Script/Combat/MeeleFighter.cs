using UnityEngine;
using System.Collections;   

public class MeeleFighter : MonoBehaviour
{
    Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public bool InAction { get; private set; } = false;
    public void TryToAttack()
    {
        if (!InAction)
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        InAction = true;
        animator.CrossFade("Attack 1 Combo 1 ", 0.2f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        yield return new WaitForSeconds(animState.length);

        InAction = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Weapon" && !InAction)
        {
            Debug.Log("Character was hit");
            StartCoroutine(PlayHitReaction());

        }
    }

    IEnumerator PlayHitReaction()
    {
        InAction = true;
        animator.CrossFade("Katana Impact", 0.2f);

        yield return null; //Wait 1 Frames

        var animState = animator.GetNextAnimatorStateInfo(1);

        yield return new WaitForSeconds(animState.length);

        InAction = false;
    }
}
