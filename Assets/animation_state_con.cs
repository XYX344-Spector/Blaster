using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class animation_state_con : MonoBehaviour
{
    Animator animator;

    int IsWalkingHash;
    int IsRunningHash;

    PlayerInput input;

    Vector2 currentMovement;
    bool MovementPressed;
    bool RunPressed;


    void Awake(){
        input = new PlayerInput();

        input.CharacterControls.Movement.performed += ctx => {
        currentMovement = ctx.ReadValue<Vector2>();
        MovementPressed =  currentMovement.x != 0 || currentMovement.y != 0;
        };

        input.CharacterControls.Run.performed += ctx => RunPressed = ctx.ReadValueAsButton();
        //Debug.Log(ctx.ReadValueAsObject());
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        IsWalkingHash = Animator.StringToHash("IsWalking");
        IsRunningHash = Animator.StringToHash("IsRunning");
        
        //the test is here
        

    }

    // Update is called once per frame
    void Update()
    {
       /* if (Input.GetKey("w")){
            animator.SetBool("IsWalking",true);
        }*/

        HandleMovement();
    }

    void HandleMovement(){

        bool IsWalking = animator.GetBool(IsWalkingHash);
        bool IsRunning = animator.GetBool(IsRunningHash);


        if (MovementPressed && !IsWalking) {
            animator.SetBool (IsWalkingHash, true);
        }

        if (!MovementPressed && IsWalking) {
            animator.SetBool (IsWalkingHash, false);

        }

        if ((MovementPressed && RunPressed) && !IsRunning) {
            animator.SetBool (IsRunningHash, true);
        }

         if ((!MovementPressed || !RunPressed) && IsRunning) {
            animator.SetBool (IsRunningHash, false);
         }

    }

    void OnEnble(){
    input.CharacterControls.Enable();

    }

    void OnDisable(){

    input.CharacterControls.Disable();
    }
}
