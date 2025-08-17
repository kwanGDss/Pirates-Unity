using UnityEngine;
using UnityEditor;

namespace PirateSurvivors
{
    public class AnimationHelper : MonoBehaviour
    {
        [Header("Animation Setup")]
        public Sprite[] idleSprites;
        public string animationName = "PirateIdle";
        public float frameRate = 8f;
        
        [ContextMenu("Create Animation Clip")]
        void CreateAnimationClip()
        {
#if UNITY_EDITOR
            if (idleSprites == null || idleSprites.Length == 0)
            {
                Debug.LogError("스프라이트 배열이 비어있습니다!");
                return;
            }

            // Animation Clip 생성
            AnimationClip clip = new AnimationClip();
            clip.frameRate = frameRate;
            
            // Sprite 키프레임 설정
            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[idleSprites.Length];
            
            for (int i = 0; i < idleSprites.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe();
                keyframes[i].time = i / frameRate;
                keyframes[i].value = idleSprites[i];
            }
            
            // Animation Curve 생성
            EditorCurveBinding spriteBinding = new EditorCurveBinding();
            spriteBinding.type = typeof(SpriteRenderer);
            spriteBinding.path = "";
            spriteBinding.propertyName = "m_Sprite";
            
            AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);
            
            // 루프 설정
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            
            // 파일 저장
            string path = $"Assets/Animations/{animationName}.anim";
            AssetDatabase.CreateAsset(clip, path);
            AssetDatabase.SaveAssets();
            
            Debug.Log($"애니메이션 클립 생성 완료: {path}");
#endif
        }
    }
}