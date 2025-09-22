using System;
using UnityEngine;

/// <summary>
/// 플레이어 관련 이벤트 정의
/// </summary>

/// <summary>
/// 플레이어 체력 변경 이벤트
/// </summary>
public class PlayerHealthChangedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }
    public float PreviousHealth { get; private set; }
    public float HealthChange { get; private set; }

    public PlayerHealthChangedEvent(float currentHealth, float maxHealth, float previousHealth)
    {
        TimeStamp = DateTime.Now;
        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
        PreviousHealth = previousHealth;
        HealthChange = currentHealth - previousHealth;
    }
}

/// <summary>
/// 플레이어 레벨 업 이벤트
/// </summary>
public class PlayerLevelUpEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int NewLevel { get; private set; }
    public int PreviousLevel { get; private set; }

    public PlayerLevelUpEvent(int newLevel, int previousLevel)
    {
        TimeStamp = DateTime.Now;
        NewLevel = newLevel;
        PreviousLevel = previousLevel;
    }
}

/// <summary>
/// 플레이어 경험치 획득 이벤트
/// </summary>
public class PlayerExpGainedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public long ExpGained { get; private set; }
    public long CurrentExp { get; private set; }
    public long NextLevelExp { get; private set; }

    public PlayerExpGainedEvent(long expGained, long currentExp, long nextLevelExp)
    {
        TimeStamp = DateTime.Now;
        ExpGained = expGained;
        CurrentExp = currentExp;
        NextLevelExp = nextLevelExp;
    }
}

/// <summary>
/// 플레이어 사망 이벤트
/// </summary>
public class PlayerDeathEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public string DeathCause { get; private set; }
    public Vector3 DeathPosition { get; private set; }

    public PlayerDeathEvent(string deathCause, Vector3 deathPosition)
    {
        TimeStamp = DateTime.Now;
        DeathCause = deathCause;
        DeathPosition = deathPosition;
    }
}

/// <summary>
/// 플레이어 부활 이벤트
/// </summary>
public class PlayerReviveEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public Vector3 RevivePosition { get; private set; }
    public string ReviveType { get; private set; }

    public PlayerReviveEvent(Vector3 revivePosition, string reviveType = "Normal")
    {
        TimeStamp = DateTime.Now;
        RevivePosition = revivePosition;
        ReviveType = reviveType;
    }
}

/// <summary>
/// 플레이어 이동 이벤트
/// </summary>
public class PlayerMovedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public Vector3 FromPosition { get; private set; }
    public Vector3 ToPosition { get; private set; }
    public float Distance { get; private set; }

    public PlayerMovedEvent(Vector3 fromPosition, Vector3 toPosition)
    {
        TimeStamp = DateTime.Now;
        FromPosition = fromPosition;
        ToPosition = toPosition;
        Distance = Vector3.Distance(fromPosition, toPosition);
    }
}

/// <summary>
/// 플레이어 공격 이벤트
/// </summary>
public class PlayerAttackEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public float Damage { get; private set; }
    public bool IsCritical { get; private set; }
    public string TargetName { get; private set; }
    public Vector3 AttackPosition { get; private set; }

    public PlayerAttackEvent(float damage, bool isCritical, string targetName, Vector3 attackPosition)
    {
        TimeStamp = DateTime.Now;
        Damage = damage;
        IsCritical = isCritical;
        TargetName = targetName;
        AttackPosition = attackPosition;
    }
}

/// <summary>
/// 플레이어 스킬 사용 이벤트
/// </summary>
public class PlayerSkillUsedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int SkillId { get; private set; }
    public string SkillName { get; private set; }
    public float ManaCost { get; private set; }
    public Vector3 CastPosition { get; private set; }

    public PlayerSkillUsedEvent(int skillId, string skillName, float manaCost, Vector3 castPosition)
    {
        TimeStamp = DateTime.Now;
        SkillId = skillId;
        SkillName = skillName;
        ManaCost = manaCost;
        CastPosition = castPosition;
    }
}