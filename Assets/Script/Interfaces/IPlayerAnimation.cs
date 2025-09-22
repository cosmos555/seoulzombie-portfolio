using System;

/// <summary>
/// 플레이어 애니메이션 시스템 인터페이스
/// 캐릭터 애니메이션 상태 관리와 전환을 정의합니다.
/// </summary>
public interface IPlayerAnimation
{
    // 이벤트
    event Action<string> OnAnimationStateChanged;
    event Action<int> OnDirectionChanged;

    // 애니메이션 제어
    void ChangeAnimationState(string newState);
    void SetAnimationSpeed(float speed);
    void SetGenderAnimations(int gender);

    // 장비 관련 애니메이션
    void RefreshEquipmentAnimations();
    void RefreshSkinAnimations();
}