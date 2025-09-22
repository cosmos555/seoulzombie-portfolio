using UnityEngine;
using System;

/// <summary>
/// 플레이어 스탯 관리 시스템
/// HP, MP, 공격력, 방어력 등의 능력치를 관리합니다.
/// </summary>
public class PlayerStats : MonoBehaviour, IPlayerStats
{
    [Header("기본 스탯")]
    public float maxHealth = 100f;
    public float maxMana = 100f;
    public float currentHealth;
    public float currentMana;

    [Header("전투 스탯")]
    public float baseAttack = 10f;
    public float baseDefense = 5f;
    public float criticalRate = 0.1f;
    public float criticalDamage = 1.5f;

    // 스탯 변경 이벤트
    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnManaChanged;
    public event Action<Stat> OnStatsChanged;

    private void Start()
    {
        InitializeStats();
    }

    /// <summary>
    /// 스탯 초기화
    /// </summary>
    private void InitializeStats()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    /// <summary>
    /// 체력 변경
    /// </summary>
    public void ModifyHealth(float amount)
    {
        float previousHealth = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (Math.Abs(currentHealth - previousHealth) > 0.01f)
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    /// <summary>
    /// 마나 변경
    /// </summary>
    public void ModifyMana(float amount)
    {
        float previousMana = currentMana;
        currentMana = Mathf.Clamp(currentMana + amount, 0, maxMana);

        if (Math.Abs(currentMana - previousMana) > 0.01f)
        {
            OnManaChanged?.Invoke(currentMana, maxMana);
        }
    }

    /// <summary>
    /// 최대 체력 설정
    /// </summary>
    public void SetMaxHealth(float newMaxHealth)
    {
        maxHealth = Mathf.Max(1, newMaxHealth);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    /// <summary>
    /// 최대 마나 설정
    /// </summary>
    public void SetMaxMana(float newMaxMana)
    {
        maxMana = Mathf.Max(0, newMaxMana);
        currentMana = Mathf.Min(currentMana, maxMana);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    /// <summary>
    /// 현재 체력 비율 반환 (0.0 ~ 1.0)
    /// </summary>
    public float GetHealthRatio()
    {
        return maxHealth > 0 ? currentHealth / maxHealth : 0f;
    }

    /// <summary>
    /// 현재 마나 비율 반환 (0.0 ~ 1.0)
    /// </summary>
    public float GetManaRatio()
    {
        return maxMana > 0 ? currentMana / maxMana : 0f;
    }

    /// <summary>
    /// 플레이어가 살아있는지 확인
    /// </summary>
    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    /// <summary>
    /// 완전 회복
    /// </summary>
    public void FullRestore()
    {
        ModifyHealth(maxHealth - currentHealth);
        ModifyMana(maxMana - currentMana);
    }

    /// <summary>
    /// 최종 스탯 계산 (장비, 버프 등 모든 보너스 포함)
    /// </summary>
    public Stat GetFinalStats()
    {
        Stat finalStats = new Stat();

        // 기본 스탯 설정
        finalStats.maxHp = (long)maxHealth;
        finalStats.maxMp = (long)maxMana;
        finalStats.attack = (long)baseAttack;
        finalStats.defence = (long)baseDefense;
        finalStats.criticalRate = criticalRate;

        // 장비 보너스, 버프 등 추가 계산 예정
        // finalStats = ApplyEquipmentBonuses(finalStats);
        // finalStats = ApplyBuffs(finalStats);

        return finalStats;
    }
}