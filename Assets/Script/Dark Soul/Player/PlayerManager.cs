using UnityEngine;
using TMPro;

public class PlayerManager : CharacterManager
{
    InputHandler inputHandler;
    Animator anim;
    CameraHandler cameraHandler;
    PlayerLocomotion playerLocomotion;
    PlayerInventory inventory;
    WeaponSlotManager weaponSlotManager;
    public PlayerStats playerStats;
   

    [Header("Player Stat Flag")]
    public bool isInteracting;
    public bool isInAir;
    public bool isGrounded;
    public bool isArmed;
    public bool isCollided;
    public bool canDoCombo;
    public bool isActive;

    //interaction UI
    public GameObject interactionPanel;
    public TMP_Text interactionCampFireText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        cameraHandler = FindAnyObjectByType<CameraHandler>();
    }

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        inventory = GetComponent<PlayerInventory>();
        inputHandler = GetComponent<InputHandler>();
        anim = GetComponentInChildren<Animator>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        weaponSlotManager = GetComponent<WeaponSlotManager>();
        isArmed = false;

        if(interactionCampFireText != null)
        {
            interactionCampFireText.gameObject.SetActive(false);
        }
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
    }

    public void CheckForInteractableObject()
    {
        RaycastHit hit;
        if (Physics.SphereCast(transform.position, 0.3f, transform.forward, out hit, 1f, cameraHandler.ignoreLayers))
        {
            if (hit.collider.tag == "Interactable" || hit.collider.tag == "CampFire")
            {
                Interactable interactable = hit.collider.GetComponent<Interactable>();
                if (interactable != null)
                {
                    CampFire campfire = hit.collider.GetComponent<CampFire>();
                    if(campfire != null && interactionCampFireText != null)
                    {
                        interactionCampFireText.gameObject.SetActive(true);
                        interactionCampFireText.text = campfire.GetLevelUpPrompt(playerStats);
                    }
                    string interactableText = interactable.interactableText;
                    if (inputHandler.interactInput)
                    {
                        hit.collider.GetComponent<Interactable>().Interact(this);
                    }
                }
            }
            else
            {
                HideInteractionPrompt();
            }
        }
        else
        {
            HideInteractionPrompt();
        }
    }

    private void HideInteractionPrompt()
    {
        if (interactionPanel != null)
        {
            interactionPanel.gameObject.SetActive(false);
            interactionCampFireText.gameObject.SetActive(false);
        }
    }
}