using UnityEngine;
using static TreeEditor.TreeGroup;

public class PlayerManager : CharacterManager
{
    InputHandler inputHandler;
    Animator anim;
    CameraHandler cameraHandler;
    PlayerLocomotion playerLocomotion;
    PlayerInventory inventory;
    WeaponSlotManager weaponSlotManager;

    [Header("Player Stat Flag")]
    public bool isInteracting;
    public bool isInAir;
    public bool isGrounded;
    public bool isArmed;
    public bool isCollided;
    public bool canDoCombo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        cameraHandler = FindAnyObjectByType<CameraHandler>();
    }

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();
        inputHandler = GetComponent<InputHandler>();
        anim = GetComponentInChildren<Animator>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        weaponSlotManager = GetComponent<WeaponSlotManager>();
        isArmed = false;
    }

    // Update is called once per frame
    void Update()
    {
        float delta = Time.deltaTime;

        isInteracting = anim.GetBool("isInteracting");
        canDoCombo = anim.GetBool("canDoCombo");


        inputHandler.TickInput(delta);
        playerLocomotion.HandleMovement(delta);
        playerLocomotion.HandleRolling(delta);
        playerLocomotion.HandleFalling(delta, playerLocomotion.moveDirection);

        CheckForInteractableObject();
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
        inputHandler.interactInput = false;
        anim.applyRootMotion = anim.GetBool("isInteracting");

        if (isInAir)
        {
            playerLocomotion.inAirTimer = playerLocomotion.inAirTimer + Time.deltaTime;
        }

        if (cameraHandler.currentLockOnTarget != null && cameraHandler.currentLockOnTarget.GetComponent<CharacterStats>().isDead)
        {
            inputHandler.lockOnInput = false;
            inputHandler.lockOnFlag = false;
            cameraHandler.ClearLockOn();
        }

    }

    public void CheckForInteractableObject()
    {
        RaycastHit hit;
        if(Physics.SphereCast(transform.position,0.3f,transform.forward, out hit, 1f, cameraHandler.ignoreLayers))
        {
            if(hit.collider.tag == "Interactable" || hit.collider.tag == "CampFire")
            {
               Interactable interactable = hit.collider.GetComponent<Interactable>();
                if(interactable != null)
                {
                    string interactableText = interactable.interactableText;
                    if (inputHandler.interactInput)
                    {
                        hit.collider.GetComponent<Interactable>().Interact(this);
                    }
                }
            }
        }
    }
}
