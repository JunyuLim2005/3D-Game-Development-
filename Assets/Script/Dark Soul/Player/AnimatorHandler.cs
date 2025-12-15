using UnityEngine;


public class AnimatorHandler : MonoBehaviour
{
    PlayerManager playerManager;
    public Animator anim;
    public InputHandler inputHandler;
    public PlayerLocomotion playerLocomotion;
    public PlayerAudio playerAudio;

    Collider collider;
    int vertical;
    int horizontal;
    public bool camRotate;

    public void Initialize()
    {
        playerManager = GetComponent<PlayerManager>();
        anim = GetComponentInChildren<Animator>();
        inputHandler = GetComponentInParent<InputHandler>();
        playerLocomotion = GetComponentInParent<PlayerLocomotion>();
        vertical = Animator.StringToHash("Vertical");
        horizontal = Animator.StringToHash("Horizontal");
        collider = GetComponentInParent<CapsuleCollider>();
        playerAudio = GetComponentInParent<PlayerAudio>();

    }

    public void UpdateAnimatorValues(float verticalMovement, float horizontalMovement, bool isSprinting)
    {
        #region Vertical
        float v = 0;
        if (verticalMovement > 0 && verticalMovement < 0.55f)
        {
            v = 0.5f;
        }
        else if (verticalMovement > 0.55f)
        {
            v = 1;
        }
        else if (verticalMovement < 0 && verticalMovement > -0.55)
        {
            v = -0.5f;
        }
        else if (verticalMovement < -0.55f)
        {
            v = -1;
        }
        else
        {
            v = 0;
        }

        #endregion

        #region Horizontal
        float h = 0;
        if (horizontalMovement > 0 && horizontalMovement < 0.55f)
        {
            h = 0.5f;
        }
        else if (horizontalMovement > 0.55f)
        {
            h = 1;
        }
        else if (horizontalMovement < 0 && horizontalMovement > -0.55)
        {
            h = -0.5f;
        }
        else if (horizontalMovement < -0.55f)
        {
            h = -1;
        }
        else
        {
            h = 0;
        }

        #endregion

        if (isSprinting)
        {
            v = 2;
            h = horizontalMovement;
        }

        anim.SetFloat(vertical, v, 0.1f, Time.deltaTime);
        anim.SetFloat(horizontal, h, 0.1f, Time.deltaTime);
    }

    public void CanRotate()
    {
        camRotate = true;
    }

    public void StopRotate()
    {
        camRotate = false;
    }

    public void PlayTargetAnimation(string targetAnim, bool isInteracting)
    {
        anim.applyRootMotion = isInteracting;
        anim.SetBool("isInteracting", isInteracting);
        anim.CrossFade(targetAnim, 0.2f);
    }

    public void EnableCombo()
    {
        anim.SetBool("canDoCombo",true);
    }

    public void DisableCombo()
    {
        anim.SetBool("canDoCombo", false);

    }


    public void EnableCapsuleCollider()
    {
        collider.enabled = true;
    }

    public void DisableCapsuleCollider()
    {
        collider.enabled = false;
    }

    private void OnAnimatorMove()
    {
        if (!anim.GetBool("isInteracting"))
            return;

        Vector3 deltaPos = anim.deltaPosition;
        Quaternion deltaRot = anim.deltaRotation;

        Vector3 moveDir = playerLocomotion.rollDirection;
        moveDir.y = 0;
        moveDir.Normalize();
        deltaPos = moveDir * deltaPos.magnitude;

        // Raycast  
        Vector3 nextPos = playerLocomotion.rigidbody.position + deltaPos;
        if (Physics.Raycast(nextPos + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1f))
        {
            nextPos.y = hit.point.y;
        }

        // Rigidbody 
        playerLocomotion.rigidbody.MovePosition(nextPos);
        playerLocomotion.rigidbody.MoveRotation(playerLocomotion.rigidbody.rotation * deltaRot);
    }

    public void PlayPlayerLightAttack01()
    {
        playerAudio.PlayLightAttack01();
    }

    public void PlayPlayerLightAttack02()
    {
        playerAudio.PlayLightAttack02();
    }

    public void PlayPlayerHeavyAttack01()
    {
        playerAudio.PlayHeavyAttack01();
    }

    public void PlayPlayerDash()
    {
        playerAudio.PlayDashAudio();
    }

    public void PlayPlayerLeftFootstep()
    {
        bool isSprinting = inputHandler.sprintFlag && inputHandler.moveAmount > 0;
        playerAudio.PlayLeftFootstep(isSprinting);
    }
    public void PlayPlayerRightFootstep()
    {
        bool isSprinting = inputHandler.sprintFlag && inputHandler.moveAmount > 0;
        playerAudio.PlayRightFootstep(isSprinting);
    }
    public void PlayPlayerDeath()
    {
        playerAudio.PlayDeathAudio();
    }

    public void PlayPlayerTakeDmg()
    {
        playerAudio.PlayTakeDmgAudio();
    }
}



