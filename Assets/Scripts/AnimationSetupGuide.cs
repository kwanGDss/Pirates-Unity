/*
 * 🎬 Unity 2D 스프라이트 애니메이션 설정 가이드
 * 
 * == 1단계: 스프라이트 준비 ==
 * 1. Assets/Sprites 폴더에 애니메이션 프레임 이미지들 넣기
 *    예: pirate_idle_01.png, pirate_idle_02.png, pirate_idle_03.png
 *    예: pirate_walk_01.png, pirate_walk_02.png, pirate_walk_03.png, pirate_walk_04.png
 * 
 * 2. 각 이미지 선택 후 Inspector에서:
 *    - Texture Type: Sprite (2D and UI)
 *    - Sprite Mode: Single
 *    - Pixels Per Unit: 100 (또는 원하는 값)
 *    - Filter Mode: Point (픽셀 아트) 또는 Bilinear
 *    - Apply 클릭
 * 
 * == 2단계: Player 오브젝트 설정 ==
 * 1. Player 오브젝트 선택
 * 2. 다음 컴포넌트들이 있는지 확인:
 *    - SpriteRenderer
 *    - SpriteAnimator (이 스크립트)
 *    - PlayerAnimationController (선택사항)
 * 
 * == 3단계: SpriteAnimator 설정 ==
 * 1. SpriteAnimator 컴포넌트에서 Animations 배열 크기 설정
 *    예: Size = 2 (Idle, Walk)
 * 
 * 2. 각 애니메이션 설정:
 *    Element 0 (Idle):
 *    - Name: "Idle"
 *    - Sprites: 유휴 애니메이션 프레임들 드래그
 *    - Frame Rate: 8 (천천히) ~ 12 (보통)
 *    - Loop: true
 * 
 *    Element 1 (Walk):
 *    - Name: "Walk"
 *    - Sprites: 걷기 애니메이션 프레임들 드래그
 *    - Frame Rate: 12 (보통) ~ 16 (빠르게)
 *    - Loop: true
 * 
 * 3. 기본 설정:
 *    - Play On Start: true
 *    - Start Animation Name: "Idle"
 *    - Sprite Renderer: Player의 SpriteRenderer 드래그
 * 
 * == 4단계: 테스트 ==
 * 플레이 모드에서:
 * - 가만히 있으면 Idle 애니메이션
 * - WASD로 움직이면 Walk 애니메이션
 * 
 * == 5단계: 추가 애니메이션 (선택사항) ==
 * 공격, 피격, 죽음 등의 애니메이션 추가 가능:
 * - Animations 배열 크기 늘리기
 * - 새 애니메이션 데이터 설정
 * - 코드에서 PlayAnimation("Attack") 호출
 * 
 * == 스크립트에서 애니메이션 제어 ==
 * SpriteAnimator spriteAnimator = GetComponent<SpriteAnimator>();
 * spriteAnimator.PlayAnimation("Walk");
 * spriteAnimator.StopAnimation();
 * spriteAnimator.SetAnimationSpeed(20f);
 */

using UnityEngine;

namespace PirateSurvivors
{
    public class AnimationSetupGuide : MonoBehaviour
    {
        [Header("이 스크립트는 가이드용입니다")]
        [TextArea(10, 20)]
        public string guide = @"
위의 주석을 참고하여 애니메이션을 설정하세요.
이 스크립트는 게임에서 사용되지 않으므로 삭제해도 됩니다.

단축키:
- Play Mode: Ctrl + P
- Scene View: Ctrl + 1
- Game View: Ctrl + 2
        ";
    }
}