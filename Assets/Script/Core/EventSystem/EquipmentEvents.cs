using System;
using UnityEngine;

/// <summary>
/// 장비 관련 이벤트 정의
/// </summary>

/// <summary>
/// 장비 착용 이벤트
/// </summary>
public class EquipmentEquippedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int ItemId { get; private set; }
    public string ItemName { get; private set; }
    public EquipmentSlot Slot { get; private set; }
    public Stat ItemStats { get; private set; }

    public EquipmentEquippedEvent(int itemId, string itemName, EquipmentSlot slot, Stat itemStats)
    {
        TimeStamp = DateTime.Now;
        ItemId = itemId;
        ItemName = itemName;
        Slot = slot;
        ItemStats = itemStats;
    }
}

/// <summary>
/// 장비 해제 이벤트
/// </summary>
public class EquipmentUnequippedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int ItemId { get; private set; }
    public string ItemName { get; private set; }
    public EquipmentSlot Slot { get; private set; }
    public Stat ItemStats { get; private set; }

    public EquipmentUnequippedEvent(int itemId, string itemName, EquipmentSlot slot, Stat itemStats)
    {
        TimeStamp = DateTime.Now;
        ItemId = itemId;
        ItemName = itemName;
        Slot = slot;
        ItemStats = itemStats;
    }
}

/// <summary>
/// 장비 업그레이드 이벤트
/// </summary>
public class EquipmentUpgradedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int ItemId { get; private set; }
    public string ItemName { get; private set; }
    public int PreviousLevel { get; private set; }
    public int NewLevel { get; private set; }
    public Stat PreviousStats { get; private set; }
    public Stat NewStats { get; private set; }

    public EquipmentUpgradedEvent(int itemId, string itemName, int previousLevel, int newLevel,
                                 Stat previousStats, Stat newStats)
    {
        TimeStamp = DateTime.Now;
        ItemId = itemId;
        ItemName = itemName;
        PreviousLevel = previousLevel;
        NewLevel = newLevel;
        PreviousStats = previousStats;
        NewStats = newStats;
    }
}

/// <summary>
/// 장비 획득 이벤트
/// </summary>
public class EquipmentObtainedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int ItemId { get; private set; }
    public string ItemName { get; private set; }
    public int Quantity { get; private set; }
    public string ObtainMethod { get; private set; }
    public Vector3 ObtainPosition { get; private set; }

    public EquipmentObtainedEvent(int itemId, string itemName, int quantity, string obtainMethod, Vector3 obtainPosition)
    {
        TimeStamp = DateTime.Now;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        ObtainMethod = obtainMethod;
        ObtainPosition = obtainPosition;
    }
}

/// <summary>
/// 스킨 착용 이벤트
/// </summary>
public class SkinEquippedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int SkinId { get; private set; }
    public string SkinName { get; private set; }
    public EquipmentSlot Slot { get; private set; }

    public SkinEquippedEvent(int skinId, string skinName, EquipmentSlot slot)
    {
        TimeStamp = DateTime.Now;
        SkinId = skinId;
        SkinName = skinName;
        Slot = slot;
    }
}

/// <summary>
/// 무기 변경 이벤트
/// </summary>
public class WeaponChangedEvent : IGameEvent
{
    public DateTime TimeStamp { get; private set; }
    public int PreviousWeaponId { get; private set; }
    public int NewWeaponId { get; private set; }
    public string PreviousWeaponName { get; private set; }
    public string NewWeaponName { get; private set; }
    public float AttackDamageChange { get; private set; }

    public WeaponChangedEvent(int previousWeaponId, int newWeaponId,
                             string previousWeaponName, string newWeaponName,
                             float attackDamageChange)
    {
        TimeStamp = DateTime.Now;
        PreviousWeaponId = previousWeaponId;
        NewWeaponId = newWeaponId;
        PreviousWeaponName = previousWeaponName;
        NewWeaponName = newWeaponName;
        AttackDamageChange = attackDamageChange;
    }
}