using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{
    CameraHandler cameraHandler;
    PlayerManager playerManager;
    Transform cameraObject;
    InputHandler inputHandler;
    public Vector3 moveDirection;

    [HideInInspector] public Transform myTransform;
    [HideInInspector] public AnimatorHandler animatorHandler;

    public new Rigidbody rigidbody;
    public GameObject normalCamera;
    public CapsuleCollider capsule;
    public Vector3 rollDirection;

    [Header("Ground & Air Detection Stats")]
    [SerializeField] float groundCheckRadius = 0.3f;
    [SerializeField] float groundCheckDistance = 0.6f;
    [SerializeField] float maxGroundAngle = 45f;
    [SerializeField] float groundDetectionRayStartPoint = 0.7f;
    [SerializeField] float minimumDistanceNeededToBeginFall = 1.5f;
    [SerializeField] float groundDirectionRayDistance = 0.2f;
    [SerializeField] float inAirTimeForDead = 8f;

    LayerMask ignoreForGroundCheck;
    public float inAirTimer;

    [Header("Stats")]
    [SerializeField] float movementSpeed = 5;
    [SerializeField] float sprintSpeed = 7;
    [SerializeField] float rotationSpeed = 10;
    [SerializeField] float fallingSpeed = 35;

    public CapsuleCollider characterCollider;
    public CapsuleCollider characterColliderBlockerCollider;
    PlayerStats playerStats;

    private void Awake()
    {
        cameraHandler = FindAnyObjectByType<CameraHandler>();
    }

    void Start()
    {
        playerManager = GetComponent<PlayerManager>();
        rigidbody = GetComponent<Rigidbody>();
        inputHandler = GetComponent<InputHandler>();
        animatorHandler = GetComponentInChildren<AnimatorHandler>();
        cameraObject = Camera.main.transform;
        myTransform = transform;
        animatorHandler.Initialize();
        capsule = GetComponent<CapsuleCollider>();
        playerStats = GetComponent<PlayerStats>();
        playerManager.isGrounded = true;
        ignoreForGroundCheck = ~(1 << 8 | 1 << 11);

        Physics.IgnoreCollision(characterCollider, characterColliderBlockerCollider, true);
    }
    #region Movement
    Vector3 normalVector;
    Vector3 targetPosition;

    private void HandleRotation(float delta)
    {
        if (inputHandler.lockOnFlag)
        {
            if (inputHandler.sprintFlag | inputHandler.rollFlag)
            {
                Vector3 targetDirection = Vector3.zero;
                targetDirection = cameraHandler.cameraTransform.forward * inputHandler.vertical;
                targetDirection += cameraHandler.cameraTransform.right * inputHandler.horizontal;
                targetDirection.Normalize();
                targetDirection.y = 0;

                if (targetDirection == Vector3.zero)
                {
                    targetDirection = transform.forward;
                }

                Quaternion tr = Quaternion.LookRotation(targetDirection);
                Quaternion targetRotation = Quaternion.Slerp(transform.rotation, tr, rotationSpeed * Time.deltaTime);

                transform.rotation = targetRotation;
            }
            else
            {
                Vector3 rotationDirection = moveDirection;
                rotationDirection = cameraHandler.currentLockOnTarget.transform.position - transform.position;
                rotationDirection.y = 0;
                rotationDirection.Normalize();
                Quaternion tr = Quaternion.LookRotation(rotationDirection);
                Quaternion targetRotation = Quaternion.Slerp(transform.rotation, tr, rotationSpeed * Time.deltaTime);
                transform.rotation = targetRotation;
            }

        }
        else
        {
            Vector3 targetDir = Vector3.zero;
            float moveOverride = inputHandler.moveAmount;

            targetDir = cameraObject.forward * inputHandler.vertical;
            targetDir += cameraObject.right * inputHandler.horizontal;

            targetDir.Normalize();
            targetDir.y = 0;
            if (targetDir == Vector3.zero)
            {
                targetDir = myTransform.forward;
            }

            float rs = rotationSpeed;
            Quaternion tr = Quaternion.LookRotation(targetDir);
            Quaternion targetRotation = Quaternion.Slerp(myTransform.rotation, tr, rs * delta);

            myTransform.rotation = targetRotation;
        }



    }

    public void HandleMovement(float delta)
    {

        moveDirection = cameraObject.forward * inputHandler.vertical;
        moveDirection += cameraObject.right * inputHandler.horizontal;
        moveDirection.Normalize();
        moveDirection.y = 0;

        float speed = movementSpeed;

        //only can SPRINT when moving
        bool canSprint = inputHandler.sprintFlag && inputHandler.moveAmount > 0;
        
        if (canSprint)
        {
            speed = sprintSpeed;
        }

        moveDirection *= speed;

        Vector3 projectedVelocity = Vector3.ProjectOnPlane(moveDirection, normalVector);
        rigidbody.linearVelocity = projectedVelocity;

        animatorHandler.UpdateAnimatorValues(inputHandler.moveAmount, 0, canSprint);


        if (animatorHandler.camRotate)
        {
            HandleRotation(delta);
        }
    }

    public void HandleRolling(float delta)
    {
        if (animatorHandler.anim.GetBool("isInteracting"))
            return;

        if (inputHandler.rollFlag)
        {
            rollDirection = cameraObject.forward * inputHandler.vertical +
                            cameraObject.right * inputHandler.horizontal;

            if (rollDirection.sqrMagnitude < 0.1f)
                rollDirection = myTransform.forward;

            rollDirection.y = 0;
            rollDirection.Normalize();

            animatorHandler.PlayTargetAnimation("Dash", true);

            myTransform.rotation = Quaternion.LookRotation(rollDirection);
        }
    }

    private bool CheckGrounded(out RaycastHit groundHit)
    {
        Vector3 origin = myTransform.position + Vector3.up * groundDetectionRayStartPoint;

        bool hit = Physics.SphereCast(
            origin,
            groundCheckRadius,
            Vector3.down,
            out groundHit,
            groundCheckDistance,
            ignoreForGroundCheck
        );

        if (!hit)
            return false;

        // 斜坡角度限制（防止判定墙为地面）
        float angle = Vector3.Angle(groundHit.normal, Vector3.up);
        if (angle > maxGroundAngle)
            return false;

        return true;
    }

    public void HandleFalling(float delta, Vector3 moveDir)
    {
        RaycastHit hit;

        bool grounded = CheckGrounded(out hit);

        if (grounded)
        {
            normalVector = hit.normal;
            playerManager.isGrounded = true;

            targetPosition = myTransform.position;
            targetPosition.y = hit.point.y;

            if (playerManager.isInAir)
            {
                if (inAirTimer > 0.3f && inAirTimer < inAirTimeForDead)
                    animatorHandler.PlayTargetAnimation("Land", true);
                else if (inAirTimer >= inAirTimeForDead)
                {
                    playerStats.TakeDamage(playerStats.maxHealth);
                }
                inAirTimer = 0;
                playerManager.isInAir = false;
            }
        }
        else
        {
            playerManager.isGrounded = false;

            if (!playerManager.isInAir)
            {
                if (!playerManager.isInteracting)
                    animatorHandler.PlayTargetAnimation("Falling", false);

                Vector3 vel = rigidbody.linearVelocity;
                vel.y = 0;
                rigidbody.linearVelocity = vel * 0.5f;

                playerManager.isInAir = true;
            }

            inAirTimer += delta;
            rigidbody.AddForce(Vector3.down * fallingSpeed);
        }

        // 平滑贴地（避免抖动）
        if (playerManager.isGrounded)
            myTransform.position = Vector3.Lerp(myTransform.position, targetPosition, delta * 10f);
    }



    #endregion


}