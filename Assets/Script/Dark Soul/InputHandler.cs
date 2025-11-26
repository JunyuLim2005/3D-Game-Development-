using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;


    public class InputHandler : MonoBehaviour
    {
        [SerializeField]
        public float horizontal;
        public float vertical;
        public float moveAmount;
        public float mouseX;
        public float mouseY;

        PlayerControls inputActions;
        CameraHandler cameraHandler;

        public bool rollInput;
        public bool rollFlag;
        public bool sprintInput;
        public bool sprintFlag;


        Vector2 movementInput;
        Vector2 cameraInput;

        private void Awake()
        {
            cameraHandler = CameraHandler.singleton;            
        }

        

        public void OnEnable()
        {
            if(inputActions == null)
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
            rollInput = inputActions.PlayerActions.Roll.IsPressed();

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
    }

