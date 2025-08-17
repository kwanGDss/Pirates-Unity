using UnityEngine;

namespace PirateSurvivors
{
    public class AnimationTester : MonoBehaviour
    {
        [Header("Animation Testing")]
        public SpriteAnimator spriteAnimator;
        public KeyCode testKey = KeyCode.Space;
        
        [Header("Animation Controls")]
        [Range(1f, 30f)]
        public float frameRate = 10f;
        
        void Start()
        {
            if (spriteAnimator == null)
                spriteAnimator = GetComponent<SpriteAnimator>();
        }
        
        void Update()
        {
            // 스페이스바로 애니메이션 재시작
            if (Input.GetKeyDown(testKey))
            {
                spriteAnimator.PlayAnimation("Idle");
            }
            
            // 실시간으로 프레임 레이트 조정
            if (spriteAnimator != null)
            {
                spriteAnimator.SetAnimationSpeed(frameRate);
            }
        }
        
        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 200, 20), "Space: Restart Animation");
            GUI.Label(new Rect(10, 30, 200, 20), $"Frame Rate: {frameRate:F1}");
        }
    }
}