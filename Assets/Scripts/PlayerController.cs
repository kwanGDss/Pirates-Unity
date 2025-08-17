using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateSurvivors
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        
        [Header("References")]
        public Rigidbody2D rb;
        public Animator animator;
        
        private Vector2 moveInput;
        private Vector2 moveVelocity;
        
        void Start()
        {
            if (rb == null)
                rb = GetComponent<Rigidbody2D>();
                
            if (animator == null)
                animator = GetComponent<Animator>();
                
            // 2D 게임 설정
            rb.gravityScale = 0f;
            rb.freezeRotation = true;  // 회전 완전히 고정
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;  // 회전 제약 추가
        }
        
        void Update()
        {
            HandleInput();
            
            // 플레이어 회전을 항상 0으로 고정
            transform.rotation = Quaternion.identity;
        }
        
        void FixedUpdate()
        {
            HandleMovement();
        }
        
        void HandleInput()
        {
            moveInput = Vector2.zero;
            
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed) moveInput.y += 1f;
                if (Keyboard.current.sKey.isPressed) moveInput.y -= 1f;
                if (Keyboard.current.aKey.isPressed) moveInput.x -= 1f;
                if (Keyboard.current.dKey.isPressed) moveInput.x += 1f;
            }
            
            moveInput = moveInput.normalized;
        }
        
        void HandleMovement()
        {
            moveVelocity = moveInput * moveSpeed;
            rb.linearVelocity = moveVelocity;
            
            // Update animator parameters
            if (animator != null)
            {
                bool isMoving = moveInput.magnitude > 0.1f;
                animator.SetBool("IsMoving", isMoving);
                
                if (isMoving)
                {
                    animator.SetFloat("MoveX", moveInput.x);
                    animator.SetFloat("MoveY", moveInput.y);
                }
            }
        }
    }
}