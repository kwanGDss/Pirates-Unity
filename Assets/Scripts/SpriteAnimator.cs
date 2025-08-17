using UnityEngine;

namespace PirateSurvivors
{
    [System.Serializable]
    public class SpriteAnimation
    {
        public string name;
        public Sprite[] sprites;
        public float frameRate = 12f;
        public bool loop = true;
    }
    
    public class SpriteAnimator : MonoBehaviour
    {
        [Header("Animation Settings")]
        public SpriteAnimation[] animations;
        public bool playOnStart = true;
        public string startAnimationName = "Idle";
        
        [Header("References")]
        public SpriteRenderer spriteRenderer;
        
        private SpriteAnimation currentAnimation;
        private int currentFrame = 0;
        private float frameTimer = 0f;
        private bool isPlaying = false;
        
        void Start()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
                
            if (playOnStart && !string.IsNullOrEmpty(startAnimationName))
            {
                PlayAnimation(startAnimationName);
            }
        }
        
        void Update()
        {
            if (isPlaying && currentAnimation != null)
            {
                UpdateAnimation();
            }
        }
        
        void UpdateAnimation()
        {
            frameTimer += Time.deltaTime;
            
            if (frameTimer >= 1f / currentAnimation.frameRate)
            {
                frameTimer = 0f;
                currentFrame++;
                
                if (currentFrame >= currentAnimation.sprites.Length)
                {
                    if (currentAnimation.loop)
                    {
                        currentFrame = 0;
                    }
                    else
                    {
                        currentFrame = currentAnimation.sprites.Length - 1;
                        isPlaying = false;
                    }
                }
                
                if (spriteRenderer != null && currentAnimation.sprites[currentFrame] != null)
                {
                    spriteRenderer.sprite = currentAnimation.sprites[currentFrame];
                }
            }
        }
        
        public void PlayAnimation(string animationName)
        {
            SpriteAnimation animation = GetAnimation(animationName);
            if (animation != null)
            {
                currentAnimation = animation;
                currentFrame = 0;
                frameTimer = 0f;
                isPlaying = true;
                
                if (spriteRenderer != null && animation.sprites.Length > 0)
                {
                    spriteRenderer.sprite = animation.sprites[0];
                }
            }
            else
            {
                Debug.LogWarning($"Animation '{animationName}' not found!");
            }
        }
        
        public void StopAnimation()
        {
            isPlaying = false;
        }
        
        public void PauseAnimation()
        {
            isPlaying = false;
        }
        
        public void ResumeAnimation()
        {
            if (currentAnimation != null)
            {
                isPlaying = true;
            }
        }
        
        public bool IsPlaying()
        {
            return isPlaying;
        }
        
        public string GetCurrentAnimationName()
        {
            return currentAnimation?.name ?? "";
        }
        
        private SpriteAnimation GetAnimation(string animationName)
        {
            foreach (var animation in animations)
            {
                if (animation.name == animationName)
                {
                    return animation;
                }
            }
            return null;
        }
        
        public void SetAnimationSpeed(float speed)
        {
            if (currentAnimation != null)
            {
                currentAnimation.frameRate = speed;
            }
        }
    }
}