using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// 플레이어 장비 시스템
/// 무기, 방어구, 스킨 등의 장비 관리를 담당합니다.
/// </summary>
public class PlayerEquipment : MonoBehaviour, IEquipmentSystem
{
    [Header("장비 슬롯")]
    [SerializeField] private Dictionary<EquipmentSlot, IEquipmentItem> equippedItems = new Dictionary<EquipmentSlot, IEquipmentItem>();

    [Header("스킨 시스템")]
    [SerializeField] private Dictionary<EquipmentSlot, IEquipmentItem> equippedSkins = new Dictionary<EquipmentSlot, IEquipmentItem>();

    // 장비 변경 이벤트
    public event Action<EquipmentSlot, IEquipmentItem> OnItemEquipped;
    public event Action<EquipmentSlot, IEquipmentItem> OnItemUnequipped;
    public event Action<EquipmentSlot, IEquipmentItem> OnSkinEquipped;

    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
        InitializeEquipmentSlots();
    }

    /// <summary>
    /// 장비 슬롯 초기화
    /// </summary>
    private void InitializeEquipmentSlots()
    {
        foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
        {
            equippedItems[slot] = null;
            equippedSkins[slot] = null;
        }
    }

    /// <summary>
    /// 아이템 장착
    /// </summary>
    public void EquipItem(IEquipmentItem item)
    {
        if (item == null) return;

        EquipmentSlot slot = item.GetEquipmentSlot();

        // 기존 아이템 해제
        if (equippedItems.ContainsKey(slot) && equippedItems[slot] != null)
        {
            UnequipItem(slot);
        }

        // 새 아이템 장착
        equippedItems[slot] = item;
        ApplyItemStats(item, true);

        OnItemEquipped?.Invoke(slot, item);
    }

    /// <summary>
    /// 아이템 해제
    /// </summary>
    public void UnequipItem(EquipmentSlot slot)
    {
        if (!equippedItems.ContainsKey(slot) || equippedItems[slot] == null) return;

        IEquipmentItem item = equippedItems[slot];
        ApplyItemStats(item, false);
        equippedItems[slot] = null;

        OnItemUnequipped?.Invoke(slot, item);
    }

    /// <summary>
    /// 스킨 장착
    /// </summary>
    public void EquipSkin(IEquipmentItem skin)
    {
        if (skin == null) return;

        EquipmentSlot slot = skin.GetEquipmentSlot();
        equippedSkins[slot] = skin;

        OnSkinEquipped?.Invoke(slot, skin);
    }

    /// <summary>
    /// 장착된 아이템 가져오기
    /// </summary>
    public IEquipmentItem GetEquippedItem(EquipmentSlot slot)
    {
        return equippedItems.ContainsKey(slot) ? equippedItems[slot] : null;
    }

    /// <summary>
    /// 장착된 스킨 가져오기
    /// </summary>
    public IEquipmentItem GetEquippedSkin(EquipmentSlot slot)
    {
        return equippedSkins.ContainsKey(slot) ? equippedSkins[slot] : null;
    }

    /// <summary>
    /// 모든 장비 해제
    /// </summary>
    public void UnequipAll()
    {
        foreach (EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
        {
            UnequipItem(slot);
        }
    }

    /// <summary>
    /// 아이템 스탯 적용/제거
    /// </summary>
    private void ApplyItemStats(IEquipmentItem item, bool apply)
    {
        if (item == null || player == null) return;

        Stat itemStats = item.GetStats();
        if (itemStats != null)
        {
            float multiplier = apply ? 1f : -1f;

            // 기본 스탯 적용
            player.attack += itemStats.attack * multiplier;
            player.defence += itemStats.defence * multiplier;
            player.maxHp += itemStats.maxHp * multiplier;

            // 추가 스탯들도 동일하게 적용
            // 다른 스탯들도 추가 예정
        }
    }

    /// <summary>
    /// 장비 상태 초기화
    /// </summary>
    public void RefreshEquipment()
    {
        // 모든 장비 스탯 다시 계산
        foreach (var kvp in equippedItems)
        {
            if (kvp.Value != null)
            {
                ApplyItemStats(kvp.Value, false);
                ApplyItemStats(kvp.Value, true);
            }
        }
    }
}

/// <summary>
/// 장비 슬롯 열거형
/// </summary>
public enum EquipmentSlot
{
    Weapon,
    Helmet,
    Armor,
    Gloves,
    Boots,
    Accessory1,
    Accessory2
}