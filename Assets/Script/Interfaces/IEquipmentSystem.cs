using System;

/// <summary>
/// 장비 시스템 인터페이스
/// 장비 착용, 해제, 관리 기능을 정의합니다.
/// </summary>
public interface IEquipmentSystem
{
    // 이벤트
    event Action<EquipmentSlot, IEquipmentItem> OnItemEquipped;
    event Action<EquipmentSlot, IEquipmentItem> OnItemUnequipped;
    event Action<EquipmentSlot, IEquipmentItem> OnSkinEquipped;

    // 장비 관리
    void EquipItem(IEquipmentItem item);
    void UnequipItem(EquipmentSlot slot);
    void EquipSkin(IEquipmentItem skin);

    // 장비 조회
    IEquipmentItem GetEquippedItem(EquipmentSlot slot);
    IEquipmentItem GetEquippedSkin(EquipmentSlot slot);

    // 전체 관리
    void UnequipAll();
    void RefreshEquipment();
}

/// <summary>
/// 장비 아이템 인터페이스
/// </summary>
public interface IEquipmentItem
{
    int GetItemId();
    string GetItemName();
    EquipmentSlot GetEquipmentSlot();
    Stat GetStats();
    bool CanEquip();
}