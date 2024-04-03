using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CameraSetting
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovementManager : MonoBehaviour
    {
        PlayerManager player;

        [Header("플레이어 매니저 스크립트")]
        [HideInInspector] public PlayerAnimatorManager animatorManager;

        [Header("#플레이어 입력 제어 변수")]
        [SerializeField] private float moveSpeed;   
        [SerializeField] private float runSpeed;    
        [SerializeField] private float jumpForce;   

        CharacterController cCon;

        [Header("#카메라 제어 변수")]
        [SerializeField] private ThirdCamController thirdCam;
        [SerializeField] float smoothRotation;

        Quaternion targetRotation;

        [Header("#점프 제어 변수")]
        [SerializeField] private float gravityModifier = 5f;
        [SerializeField] private Vector3 groundCheckPoint;
        [SerializeField] private float groundCheckRadius; 
        [SerializeField] private LayerMask groundLayer;   
        private bool isGrounded;                          

        private float activeMoveSpeed; 
        private Vector3 movement;

        [Header("#애니메이터")]
        private Animator playerAnimator;

        private void Awake()
        {
            runSpeed = moveSpeed * 3.2f;
            player = GetComponent<PlayerManager>();
            cCon = GetComponent<CharacterController>();
            playerAnimator = GetComponentInChildren<Animator>();
        }

        private void Start()
        {
            cCon.enabled = true;
        }

        void Update()
        {
            HandleMovement();
            HandleComboAttack();
            HandleActionInput();
        }

        private void GroundCheck()
        {
            isGrounded = Physics.CheckSphere(transform.TransformPoint(groundCheckPoint), groundCheckRadius, groundLayer);
            playerAnimator.SetBool("IsGround", isGrounded);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0, 1, 0, 0.5f);
            Gizmos.DrawWireSphere(transform.TransformPoint(groundCheckPoint), groundCheckRadius);
        }

        private void HandleMovement()
        {
            if (player.isPerformingAction)
                return;

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 moveInput = new Vector3(horizontal, 0, vertical).normalized;
            float moveAmount = Mathf.Clamp01(Mathf.Abs(horizontal) + Mathf.Abs(vertical));

            Vector3 moveDirection = thirdCam.transform.forward * moveInput.z + thirdCam.transform.right * moveInput.x;
            moveDirection.y = 0;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                moveAmount++;
                activeMoveSpeed = runSpeed;
                playerAnimator.SetBool("IsRun", true);
            }
            else
            {
                activeMoveSpeed = moveSpeed;
                playerAnimator.SetBool("IsRun", false);
            }


            float yValue = movement.y;

            movement = moveDirection * activeMoveSpeed;

            movement.y = yValue;

            GroundCheck();

            if (cCon.isGrounded)
            {
                movement.y = 0;
            }

            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                playerAnimator.CrossFade("Jump", 0.2f);
                // 두 번째 매개변수 : 현재 State에서 실행하고 싶은 애니메이션을 자동으로 Blend해주는 시간
                movement.y = jumpForce;
            }

            movement.y += Physics.gravity.y * gravityModifier * Time.deltaTime;

            if (moveAmount > 0)
            {
                targetRotation = Quaternion.LookRotation(moveDirection);
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, smoothRotation);
            cCon.Move(movement * Time.deltaTime);
            playerAnimator.SetFloat("moveAmount", moveAmount, 0.1f, Time.deltaTime);
            // damptime : 1번 째 변수(이전 값), 2번 째 변수(변화 시키고 싶은 값)
        }

        private void HandleActionInput()
        {
            if(Input.GetMouseButtonDown(0))
            {
                HandleAttackAction();
            }
        }

        private void HandleAttackAction()
        {
            player.PlayerAnimationManager.PlayerTargetActionAnimation("ATK0", true);
            player.canCombo = true; // canCombo True 일 때만 콤보 어택을 할수 있게 제어 변수 선언
        }

        private void HandleComboAttack()
        {
            if (!player.canCombo)   // 예외 처리
                return;

            // 콤보 어택을 사용할 키 설정

            if(Input.GetMouseButtonDown(0))
            {
                player.animator.SetTrigger("doAttack");
            }
        }
    } 
}
