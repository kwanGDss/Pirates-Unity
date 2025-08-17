using UnityEngine;

namespace PirateSurvivors
{
    public class PlayerAnimationController : MonoBehaviour
    {
        [Header("References")]
        public SpriteAnimator spriteAnimator;
        public PlayerController playerController;
        
        private Vector2 lastMoveDirection = Vector2.zero;
        private bool wasMoving = false;
        
        void Start()
        {
            if (spriteAnimator == null)
                spriteAnimator = GetComponent<SpriteAnimator>();
                
            if (playerController == null)
                playerController = GetComponent<PlayerController>();
        }
        
        void Update()
        {
            UpdateAnimations();
        }
        
        void UpdateAnimations()
        {
            if (playerController == null || spriteAnimator == null) return;
            
            // 현재 이동 상태 확인
            bool isMoving = playerController.rb.linearVelocity.magnitude > 0.1f;
            
            // 애니메이션 상태 결정
            if (isMoving)
            {
                if (!wasMoving || spriteAnimator.GetCurrentAnimationName() != "Walk")
                {
                    spriteAnimator.PlayAnimation("Walk");
                }
                lastMoveDirection = playerController.rb.linearVelocity.normalized;
            }
            else
            {
                if (wasMoving || spriteAnimator.GetCurrentAnimationName() != "Idle")
                {
                    spriteAnimator.PlayAnimation("Idle");
                }
            }
            
            wasMoving = isMoving;
        }
        
        // 특정 애니메이션 재생 (외부에서 호출 가능)
        public void PlayAnimation(string animationName)
        {
            if (spriteAnimator != null)
            {
                spriteAnimator.PlayAnimation(animationName);
            }
        }
        
        // 공격 애니메이션 등 일회성 애니메이션
        public void PlayOneShotAnimation(string animationName)
        {
            if (spriteAnimator != null)
            {
                spriteAnimator.PlayAnimation(animationName);
            }
        }
    }
}