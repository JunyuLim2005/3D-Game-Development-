using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Character Speed Settings")]
    [SerializeField] float moveSpeed = 5f;
    float sprintMultiplier = 2f;
    [SerializeField] float rotateSpeed = 500f;
    CameraController camController;

    [Header("Ground Check Settings")]
    [SerializeField] float groundCheckRadius = 0.1f;
    [SerializeField] Vector3 groundCheckOffset;
    [SerializeField] LayerMask groundLayer;

    bool isGrounded;
    float ySpeed;

    Quaternion targetRotation;
    Animator animator;
    CharacterController characterController;
    MeeleFighter meeleFighter;
    StaminaController staminaController;
    private void Awake()
    {
        camController = Camera.main.GetComponent<CameraController>();
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        meeleFighter = GetComponent<MeeleFighter>();
        staminaController = GetComponent<StaminaController>();  
    }

    // Update is called once per frame
    void Update()
    {
        if (meeleFighter.InAction) {
            animator.SetFloat("moveAction", 0f);
            return;
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float moveAmount = Mathf.Clamp01(Mathf.Abs(h) + Mathf.Abs(v));

        var moveInput = new Vector3(h,0, v).normalized;

        var moveDirection = camController.PlaneRotation * moveInput;

        GroundCheck();

        if (isGrounded)
        {
            ySpeed = -0.5f;
        }
        else
        {
            ySpeed += Physics.gravity.y * Time.deltaTime;
        }

        bool isTrySToSprint = Input.GetKey(KeyCode.LeftShift) && moveAmount > 0;
        bool isSprinting = false;

        if(isTrySToSprint && staminaController != null)
        {
            if(staminaController.ConsumeSprintStamina())
            {
                isSprinting = true;
            }
        }

        float currentSpeed = isSprinting ? moveSpeed * sprintMultiplier : moveSpeed;
        var velocity = moveDirection * currentSpeed;
        velocity.y = ySpeed;

        characterController.Move(velocity * Time.deltaTime);

        if (moveAmount > 0)
        {                
            targetRotation = Quaternion.LookRotation(moveDirection);
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

        float animSpeed = isSprinting ? moveAmount * sprintMultiplier : moveAmount;
        animator.SetFloat("moveAction", animSpeed, 0.2f, Time.deltaTime);
    }

    void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius);
    }
}
