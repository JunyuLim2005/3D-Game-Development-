using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    InputHandler inputHandler;
    Animator anim;
    CameraHandler cameraHandler;
    PlayerLocomotion playerLocomotion;
    PlayerInventory inventory;

    [Header("Player Stat Flag")]
    public bool isInteracting;
    public bool playerRootMotion;
    public bool isInAir;
    public bool isGrounded;
    public bool isArmed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        cameraHandler = CameraHandler.singleton;
    }

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();
        inputHandler = GetComponent<InputHandler>();
        anim = GetComponentInChildren<Animator>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        isArmed = false;
    }

    // Update is called once per frame
    void Update()
    {
        float delta = Time.deltaTime;

        isInteracting = anim.GetBool("isInteracting");
        inputHandler.rollFlag = false;

        inputHandler.TickInput(delta);
        playerLocomotion.HandleMovement(delta);
        playerLocomotion.HandleRolling(delta);
        playerLocomotion.HandleFalling(delta, playerLocomotion.moveDirection);
        playerRootMotion = anim.hasRootMotion;
        inventory.HandleWeapon();
    }

    private void FixedUpdate()
    {
        float delta = Time.deltaTime;
        if (cameraHandler != null)
        {
            cameraHandler.FollowTarget(delta);
            cameraHandler.HandleCameraRotation(delta, inputHandler.mouseX, inputHandler.mouseY);
        }
    }

    private void LateUpdate()
    {
        inputHandler.rollFlag = false;
        inputHandler.sprintFlag = false;
        inputHandler.weaponFlag = false;
        inputHandler.lightInput = false;
        inputHandler.heavyInput = false;

        if (isInAir)
        {
            playerLocomotion.inAirTimer = playerLocomotion.inAirTimer + Time.deltaTime;
        }
    }
}
