using UnityEngine;

/// <summary>
/// 플레이어 전용 설정
/// 플레이어 스탯, 스킬, 장비 관련 설정을 관리합니다.
/// </summary>
[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Config/Player Config", order = 2)]
public class PlayerConfig : ScriptableObject
{
    [Header("=== 기본 스탯 ===")]
    [Space(5)]

    [Header("체력 관련")]
    [Range(50f, 1000f)]
    public float maxHealth = 100f;

    [Range(1f, 50f)]
    public float healthRegenerationRate = 1f;

    [Range(0f, 10f)]
    public float healthRegenerationDelay = 5f;

    [Header("마나 관련")]
    [Range(10f, 500f)]
    public float maxMana = 50f;

    [Range(1f, 20f)]
    public float manaRegenerationRate = 5f;

    [Range(0f, 5f)]
    public float manaRegenerationDelay = 2f;

    [Header("=== 전투 스탯 ===")]
    [Space(5)]

    [Header("공격력")]
    [Range(5f, 200f)]
    public float baseAttackDamage = 10f;

    [Range(0.1f, 10f)]
    public float attackSpeed = 1f;

    [Range(10f, 300f)]
    public float attackRange = 50f;

    [Header("방어력")]
    [Range(0f, 100f)]
    public float baseDefense = 5f;

    [Range(0f, 0.9f)]
    public float maxDamageReduction = 0.75f;

    [Header("크리티컬")]
    [Range(0f, 1f)]
    public float criticalChance = 0.1f;

    [Range(1f, 10f)]
    public float criticalMultiplier = 2f;

    [Header("=== 이동 및 기동성 ===")]
    [Space(5)]

    [Range(1f, 30f)]
    public float moveSpeed = 5f;

    [Range(5f, 50f)]
    public float jumpForce = 15f;

    [Range(1, 5)]
    public int maxJumpCount = 2;

    [Range(0.1f, 2f)]
    public float dashDistance = 3f;

    [Range(1f, 10f)]
    public float dashCooldown = 3f;

    [Header("=== 스킬 시스템 ===")]
    [Space(5)]

    [Range(1, 8)]
    public int maxActiveSkills = 4;

    [Range(0.1f, 5f)]
    public float globalCooldownTime = 0.5f;

    [Range(1f, 10f)]
    public float skillDamageMultiplier = 1.5f;

    [Header("패시브 스킬")]
    [Range(0, 20)]
    public int maxPassiveSkills = 10;

    [Header("=== 레벨링 시스템 ===")]
    [Space(5)]

    [Range(1, 1000)]
    public int maxLevel = 100;

    [Range(10, 10000)]
    public int baseExpRequirement = 100;

    [Range(1f, 3f)]
    public float expGrowthFactor = 1.2f;

    [Header("스탯 포인트")]
    [Range(1, 20)]
    public int statPointsPerLevel = 5;

    [Range(1, 10)]
    public int skillPointsPerLevel = 1;

    [Header("=== 장비 시스템 ===")]
    [Space(5)]

    [Range(5, 50)]
    public int maxInventorySize = 30;

    [Range(3, 20)]
    public int maxEquipmentSets = 5;

    [Header("강화 시스템")]
    [Range(1, 30)]
    public int maxEnhancementLevel = 15;

    [Range(0.1f, 2f)]
    public float enhancementStatMultiplier = 0.1f;

    [Header("=== 생존 시스템 ===")]
    [Space(5)]

    [Range(1f, 60f)]
    public float reviveTime = 5f;

    [Range(0f, 1f)]
    public float reviveHealthPercentage = 0.5f;

    [Range(1, 10)]
    public int maxReviveCount = 3;

    [Header("무적 시간")]
    [Range(0.5f, 5f)]
    public float invulnerabilityDuration = 2f;

    [Header("=== 특수 능력 ===")]
    [Space(5)]

    [Header("변신 시스템")]
    public bool enableTransformation = true;

    [Range(10f, 300f)]
    public float transformationDuration = 30f;

    [Range(1f, 10f)]
    public float transformationCooldown = 120f;

    [Header("버서커 모드")]
    public bool enableBerserkerMode = true;

    [Range(0.1f, 0.9f)]
    public float berserkerHealthThreshold = 0.3f;

    [Range(1.1f, 5f)]
    public float berserkerDamageMultiplier = 2f;

    /// <summary>
    /// 레벨에 따른 필요 경험치 계산
    /// </summary>
    public long GetExpRequirement(int level)
    {
        if (level <= 1) return baseExpRequirement;
        return Mathf.RoundToInt(baseExpRequirement * Mathf.Pow(expGrowthFactor, level - 1));
    }

    /// <summary>
    /// 레벨에 따른 기본 스탯 계산
    /// </summary>
    public float GetLevelBasedStat(float baseStat, int level, float growthRate = 0.05f)
    {
        return baseStat * (1f + growthRate * (level - 1));
    }

    /// <summary>
    /// 방어력에 따른 데미지 감소율 계산
    /// </summary>
    public float CalculateDamageReduction(float defense)
    {
        float reduction = defense / (defense + 100f);
        return Mathf.Min(reduction, maxDamageReduction);
    }

    /// <summary>
    /// 크리티컬 히트 여부 판정
    /// </summary>
    public bool RollCriticalHit()
    {
        return Random.Range(0f, 1f) < criticalChance;
    }

    /// <summary>
    /// 최종 공격력 계산
    /// </summary>
    public float CalculateFinalDamage(float baseDamage, bool isCritical = false)
    {
        float finalDamage = baseDamage;

        if (isCritical)
        {
            finalDamage *= criticalMultiplier;
        }

        return finalDamage;
    }

    /// <summary>
    /// 버서커 모드 활성화 조건 확인
    /// </summary>
    public bool ShouldActivateBerserkerMode(float currentHealth, float maxHealth)
    {
        if (!enableBerserkerMode) return false;
        return (currentHealth / maxHealth) <= berserkerHealthThreshold;
    }

    /// <summary>
    /// 설정 유효성 검사
    /// </summary>
    public void ValidateSettings()
    {
        maxHealth = Mathf.Clamp(maxHealth, 50f, 1000f);
        maxMana = Mathf.Clamp(maxMana, 10f, 500f);

        baseAttackDamage = Mathf.Clamp(baseAttackDamage, 5f, 200f);
        attackSpeed = Mathf.Clamp(attackSpeed, 0.1f, 10f);

        criticalChance = Mathf.Clamp01(criticalChance);
        maxDamageReduction = Mathf.Clamp(maxDamageReduction, 0f, 0.9f);

        maxLevel = Mathf.Clamp(maxLevel, 1, 1000);
        berserkerHealthThreshold = Mathf.Clamp01(berserkerHealthThreshold);
        reviveHealthPercentage = Mathf.Clamp01(reviveHealthPercentage);
    }

    /// <summary>
    /// 기본값으로 리셋
    /// </summary>
    [ContextMenu("Reset to Default")]
    public void ResetToDefault()
    {
        maxHealth = 100f;
        healthRegenerationRate = 1f;
        healthRegenerationDelay = 5f;

        maxMana = 50f;
        manaRegenerationRate = 5f;
        manaRegenerationDelay = 2f;

        baseAttackDamage = 10f;
        attackSpeed = 1f;
        attackRange = 50f;

        baseDefense = 5f;
        maxDamageReduction = 0.75f;

        criticalChance = 0.1f;
        criticalMultiplier = 2f;

        moveSpeed = 5f;
        jumpForce = 15f;
        maxJumpCount = 2;

        maxActiveSkills = 4;
        globalCooldownTime = 0.5f;

        maxLevel = 100;
        baseExpRequirement = 100;
        expGrowthFactor = 1.2f;

        reviveTime = 5f;
        reviveHealthPercentage = 0.5f;
        maxReviveCount = 3;

        enableTransformation = true;
        enableBerserkerMode = true;
        berserkerHealthThreshold = 0.3f;
        berserkerDamageMultiplier = 2f;
    }

    private void OnValidate()
    {
        ValidateSettings();
    }
}