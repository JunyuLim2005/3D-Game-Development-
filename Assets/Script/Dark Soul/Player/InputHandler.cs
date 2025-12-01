using Unity.Cinemachine;
using UnityEngine;


public class InputHandler : MonoBehaviour
{
    [SerializeField]
    public float horizontal;
    public float vertical;
    public float moveAmount;
    public float mouseX;
    public float mouseY;

    CameraHandler cameraHandler;
    PlayerManager playerManager;
    PlayerControls inputActions;
    PlayerAttack playerAttack;
    PlayerInventory inventory;

    public bool rollInput;
    public bool rollFlag;
    public bool sprintInput;
    public bool sprintFlag;
    public bool weaponInput;
    public bool weaponFlag;
    public bool lightInput;
    public bool heavyInput;
    public bool interactInput;

    public bool comboFlag;

    public bool lockOnFlag;
    public bool lockOnInput;
    public bool leftLockInput;
    public bool rightLockInput;

    Vector2 movementInput;
    Vector2 cameraInput;

    private void Awake()
    {
        cameraHandler = FindAnyObjectByType<CameraHandler>();
        playerManager = GetComponent<PlayerManager>();
        playerAttack= GetComponent<PlayerAttack>();
        inventory= GetComponent<PlayerInventory>();
    }

    public void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new PlayerControls();
            inputActions.PlayerMovement.Movement.performed += inputActions => movementInput = inputActions.ReadValue<Vector2>();
            inputActions.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();
        }

        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    public void TickInput(float delta)
    {
        MoveInput(delta);
        RollInput(delta);
        SprintInput(delta);
        KatanaInput(delta);
        AttackInput(delta);
        InteractInput(delta);
        LockOnInput();
    }

    private void MoveInput(float delta)
    {
        horizontal = movementInput.x;
        vertical = movementInput.y;
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontal) + Mathf.Abs(vertical));
        mouseX = cameraInput.x;
        mouseY = cameraInput.y;
    }

    private void RollInput(float delta)
    {
        rollInput = inputActions.PlayerActions.Roll.triggered;

        if (rollInput)
        {
            rollFlag = true;
        }
    }

    private void SprintInput(float delta)
    {
        sprintInput = inputActions.PlayerActions.Sprint.IsPressed();

        if (sprintInput)
        {
            sprintFlag = true;
        }
    }

    private void KatanaInput(float delta)
    {
        weaponInput = inputActions.PlayerActions.Katana.IsPressed();

        if (weaponInput)
        {
            weaponFlag = true;
        }
    }

    private void AttackInput(float delta)
    {
        lightInput =  inputActions.PlayerActions.LightAttack.IsPressed();
        heavyInput = inputActions.PlayerActions.HeavyAttack.IsPressed();

        if (lightInput)
        {
            if (playerManager.canDoCombo)
            {
                comboFlag = true;
                playerAttack.HandleWeaponCombo(inventory.weapon);
                comboFlag = false ;
            }
            else
            {
                if (playerManager.isInteracting)
                    return;
                if (playerManager.canDoCombo)
                    return;

                playerAttack.HandleLightAttack(inventory.weapon);
            }
               
        }

        if (heavyInput)
        {
            playerAttack.HandleHeavyAttack(inventory.weapon);
        }
    }

    private void InteractInput(float delta)
    {
        interactInput = inputActions.PlayerActions.Interact.triggered;
    }

    private void LockOnInput()
    {
        lockOnInput = inputActions.PlayerActions.LockOn.IsPressed();
        leftLockInput = inputActions.PlayerMovement.LockOnLeft.IsPressed();
        rightLockInput = inputActions.PlayerMovement.LockOnRight.IsPressed();

        if (lockOnInput && !lockOnFlag )
        {
            lockOnInput = false;
           
            cameraHandler.HandleLockOn();
            if(cameraHandler.nearestLockOnTarget != null)
            {
                cameraHandler.currentLockOnTarget = cameraHandler.nearestLockOnTarget;
                lockOnFlag = true;
            }

        }else if(lockOnInput && lockOnFlag)
        {
            lockOnInput=false;
            lockOnFlag = false;
            cameraHandler.ClearLockOn();
        }

        if(lockOnFlag && leftLockInput)
        {
            leftLockInput=false;
            cameraHandler.HandleLockOn();
            if (cameraHandler.leftLockTarget != null)
            {
                cameraHandler.currentLockOnTarget=cameraHandler.leftLockTarget;

            }
        }

        if (lockOnFlag && rightLockInput)
        {
            rightLockInput = false;
            cameraHandler.HandleLockOn();
            if (cameraHandler.rightLockTarget != null)
            {
                cameraHandler.currentLockOnTarget = cameraHandler.rightLockTarget;

            }
        }

        cameraHandler.SetCameraHeight();
    }
}

