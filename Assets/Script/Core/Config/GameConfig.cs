using UnityEngine;

/// <summary>
/// 게임 전체 설정을 관리하는 ScriptableObject
/// 게임 밸런스, 성능 설정, 기본값들을 포함합니다.
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/Game Config", order = 1)]
public class GameConfig : ScriptableObject
{
    [Header("=== 플레이어 설정 ===")]
    [Space(5)]

    [Header("기본 스탯")]
    [Range(50f, 500f)]
    public float baseHealth = 100f;

    [Range(10f, 200f)]
    public float baseMana = 50f;

    [Range(5f, 100f)]
    public float baseAttack = 10f;

    [Range(0f, 50f)]
    public float baseDefense = 5f;

    [Header("이동 및 점프")]
    [Range(1f, 20f)]
    public float moveSpeed = 5f;

    [Range(5f, 30f)]
    public float jumpForce = 15f;

    [Header("공격 설정")]
    [Range(0.1f, 5f)]
    public float attackSpeed = 1f;

    [Range(10f, 200f)]
    public float attackRange = 50f;

    [Range(1, 10)]
    public int maxComboCount = 3;

    [Header("=== 전투 시스템 ===")]
    [Space(5)]

    [Header("크리티컬")]
    [Range(0f, 1f)]
    public float baseCriticalRate = 0.1f;

    [Range(1f, 5f)]
    public float baseCriticalDamage = 1.5f;

    [Header("상태이상")]
    [Range(1f, 10f)]
    public float poisonDuration = 3f;

    [Range(1f, 20f)]
    public float stunDuration = 1.5f;

    [Range(1f, 30f)]
    public float burnDuration = 5f;

    [Header("=== 게임 밸런스 ===")]
    [Space(5)]

    [Header("경험치 및 레벨")]
    [Range(10, 1000)]
    public int baseExpRequirement = 100;

    [Range(1.1f, 2f)]
    public float expGrowthRate = 1.2f;

    [Range(1, 1000)]
    public int maxLevel = 100;

    [Header("몬스터 설정")]
    [Range(1, 100)]
    public int maxMonsterCount = 50;

    [Range(0.5f, 5f)]
    public float monsterSpawnRate = 1f;

    [Range(1f, 10f)]
    public float difficultyMultiplier = 1f;

    [Header("=== 경제 시스템 ===")]
    [Space(5)]

    [Header("기본 재화")]
    public long startingGold = 1000;
    public int startingDiamond = 10;

    [Header("상점 설정")]
    [Range(0.5f, 2f)]
    public float shopPriceMultiplier = 1f;

    [Range(0f, 0.5f)]
    public float discountRate = 0.1f;

    [Header("=== 성능 설정 ===")]
    [Space(5)]

    [Header("오브젝트 풀링")]
    [Range(10, 200)]
    public int defaultPoolSize = 50;

    [Range(50, 500)]
    public int maxPoolSize = 200;

    [Header("프레임레이트")]
    [Range(30, 120)]
    public int targetFrameRate = 60;

    public bool enableVSync = true;

    [Header("품질 설정")]
    [Range(0, 5)]
    public int qualityLevel = 3;

    public bool enableParticleEffects = true;
    public bool enablePostProcessing = true;

    [Header("=== 사운드 설정 ===")]
    [Space(5)]

    [Range(0f, 1f)]
    public float masterVolume = 1f;

    [Range(0f, 1f)]
    public float bgmVolume = 0.7f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("=== 디버그 설정 ===")]
    [Space(5)]

    public bool enableDebugMode = false;
    public bool showFPS = false;
    public bool enableLogging = true;
    public bool enableCheats = false;

    /// <summary>
    /// 레벨에 따른 필요 경험치 계산
    /// </summary>
    public long GetExpRequirement(int level)
    {
        if (level <= 1) return baseExpRequirement;
        return Mathf.RoundToInt(baseExpRequirement * Mathf.Pow(expGrowthRate, level - 1));
    }

    /// <summary>
    /// 누적 경험치 계산
    /// </summary>
    public long GetTotalExpRequirement(int targetLevel)
    {
        long totalExp = 0;
        for (int i = 1; i < targetLevel; i++)
        {
            totalExp += GetExpRequirement(i);
        }
        return totalExp;
    }

    /// <summary>
    /// 난이도에 따른 몬스터 스탯 배율
    /// </summary>
    public float GetMonsterStatMultiplier()
    {
        return difficultyMultiplier;
    }

    /// <summary>
    /// 품질 설정에 따른 파티클 효과 활성화 여부
    /// </summary>
    public bool ShouldEnableParticles()
    {
        return enableParticleEffects && qualityLevel >= 2;
    }

    /// <summary>
    /// 설정 유효성 검사
    /// </summary>
    public void ValidateSettings()
    {
        baseHealth = Mathf.Clamp(baseHealth, 50f, 500f);
        baseMana = Mathf.Clamp(baseMana, 10f, 200f);
        baseAttack = Mathf.Clamp(baseAttack, 5f, 100f);

        attackSpeed = Mathf.Clamp(attackSpeed, 0.1f, 5f);
        attackRange = Mathf.Clamp(attackRange, 10f, 200f);

        maxLevel = Mathf.Clamp(maxLevel, 1, 1000);
        qualityLevel = Mathf.Clamp(qualityLevel, 0, 5);

        masterVolume = Mathf.Clamp01(masterVolume);
        bgmVolume = Mathf.Clamp01(bgmVolume);
        sfxVolume = Mathf.Clamp01(sfxVolume);
    }

    /// <summary>
    /// 기본값으로 리셋
    /// </summary>
    [ContextMenu("Reset to Default")]
    public void ResetToDefault()
    {
        baseHealth = 100f;
        baseMana = 50f;
        baseAttack = 10f;
        baseDefense = 5f;

        moveSpeed = 5f;
        jumpForce = 15f;

        attackSpeed = 1f;
        attackRange = 50f;
        maxComboCount = 3;

        baseCriticalRate = 0.1f;
        baseCriticalDamage = 1.5f;

        baseExpRequirement = 100;
        expGrowthRate = 1.2f;
        maxLevel = 100;

        maxMonsterCount = 50;
        monsterSpawnRate = 1f;
        difficultyMultiplier = 1f;

        startingGold = 1000;
        startingDiamond = 10;

        defaultPoolSize = 50;
        maxPoolSize = 200;
        targetFrameRate = 60;
        enableVSync = true;
        qualityLevel = 3;

        masterVolume = 1f;
        bgmVolume = 0.7f;
        sfxVolume = 1f;

        enableDebugMode = false;
        showFPS = false;
        enableLogging = true;
        enableCheats = false;
    }

    private void OnValidate()
    {
        ValidateSettings();
    }
}