using UnityEngine;
using System;

/// <summary>
/// 플레이어 전투 시스템 인터페이스
/// 공격, 스킬, 피해 처리 등의 전투 기능을 정의합니다.
/// </summary>
public interface IPlayerCombat
{
    // 이벤트
    event Action<Deal> OnDamageDealt;
    event Action<float> OnDamageTaken;
    event Action<int> OnActiveSkillUsed;
    event Action OnCombatStart;
    event Action OnCombatEnd;

    // 전투 액션
    void PerformBasicAttack();
    ErrMsg UseActiveSkill(int skillId);
    void TakeDamage(float damage);

    // 타겟 관리
    void SetTarget(Transform target);
    Transform GetCurrentTarget();

    // 상태 확인
    bool IsInCombat();

    // 데미지 계산
    Deal CreateDamageDealer();
}