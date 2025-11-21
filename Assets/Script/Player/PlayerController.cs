using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Character Speed Settings")]
    [SerializeField] float moveSpeed = 5f;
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
    private void Awake()
    {
        camController = Camera.main.GetComponent<CameraController>();
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        meeleFighter = GetComponent<MeeleFighter>();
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

        var velocity = moveDirection * moveSpeed;
        velocity.y = ySpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            velocity.x *= 2;
        }
        characterController.Move(velocity * Time.deltaTime);

        if (moveAmount > 0)
        {                
            targetRotation = Quaternion.LookRotation(moveDirection);
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.LeftShift))
        {
            animator.SetFloat("moveAction", moveAmount * 2, 0.2f, Time.deltaTime);
        }
        else
        {
            animator.SetFloat("moveAction", moveAmount, 0.2f, Time.deltaTime);
        }
        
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
