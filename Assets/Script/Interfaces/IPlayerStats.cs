using System;

/// <summary>
/// 플레이어 스탯 관리 인터페이스
/// 체력, 마나, 기본 능력치 관리를 담당합니다.
/// </summary>
public interface IPlayerStats
{
    // 프로퍼티
    float currentHealth { get; }
    float currentMana { get; }
    float maxHealth { get; }
    float maxMana { get; }
    float baseAttack { get; }
    float baseDefense { get; }
    float criticalRate { get; }
    float criticalDamage { get; }

    // 이벤트
    event Action<float, float> OnHealthChanged;
    event Action<float, float> OnManaChanged;
    event Action<Stat> OnStatsChanged;

    // 체력 관리
    void ModifyHealth(float amount);
    void SetMaxHealth(float newMaxHealth);
    float GetHealthRatio();

    // 마나 관리
    void ModifyMana(float amount);
    void SetMaxMana(float newMaxMana);
    float GetManaRatio();

    // 상태 확인
    bool IsAlive();
    void FullRestore();

    // 스탯 계산
    Stat GetFinalStats();
}