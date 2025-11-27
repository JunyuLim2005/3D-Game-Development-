using UnityEngine;


public class AnimatorHandler : MonoBehaviour
{
    PlayerManager playerManager;
    public Animator anim;
    public InputHandler inputHandler;
    public PlayerLocomotion playerLocomotion;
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

    private void OnAnimatorMove()
    {
        if (anim.GetBool("isInteracting") ==  false)
        {

            return;
        }

        float delta = Time.deltaTime;
        playerLocomotion.rigidbody.linearDamping = 0;
        Vector3 deltaPosition = anim.deltaPosition;
        Debug.Log("DeltaPosition: " + deltaPosition);
        deltaPosition.y = 0;
        Vector3 velocity = deltaPosition / delta;
        playerLocomotion.rigidbody.linearVelocity = velocity;


        //Vector3 adds = new Vector3(2, 0, 0);
        //Vector3 deltaPosition = anim.deltaPosition;
        //deltaPosition.y = 0f; // if you want to ignore vertical motion
        //Debug.Log("DeltaPosition: " + deltaPosition);
        //// apply with physics so collisions still work
        //Rigidbody rb = playerLocomotion.rigidbody;
        //Vector3 newPos = rb.position + deltaPosition + adds;
        //rb.MovePosition(newPos);

        //Quaternion deltaRot = anim.deltaRotation;
        //rb.MoveRotation(rb.rotation * deltaRot);
    }
}


