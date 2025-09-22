using UnityEngine;

/// <summary>
/// 플레이어 이동 명령
/// </summary>
public class MoveCommand : ICommand
{
    private PlayerController playerController;
    private Vector3 targetPosition;
    private Vector3 previousPosition;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public MoveCommand(PlayerController playerController, Vector3 targetPosition)
    {
        this.playerController = playerController;
        this.targetPosition = targetPosition;
        this.previousPosition = playerController.transform.position;
        CanUndo = true;
        Description = $"이동: {previousPosition} -> {targetPosition}";
    }

    public void Execute()
    {
        if (playerController != null)
        {
            previousPosition = playerController.transform.position;
            playerController.SetPosition(targetPosition);
        }
    }

    public void Undo()
    {
        if (playerController != null)
        {
            playerController.SetPosition(previousPosition);
        }
    }
}

/// <summary>
/// 플레이어 공격 명령
/// </summary>
public class AttackCommand : ICommand
{
    private PlayerCombat playerCombat;
    private Transform target;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public AttackCommand(PlayerCombat playerCombat, Transform target = null)
    {
        this.playerCombat = playerCombat;
        this.target = target;
        CanUndo = false; // 공격은 취소 불가
        Description = target != null ? $"공격: {target.name}" : "기본 공격";
    }

    public void Execute()
    {
        if (playerCombat != null)
        {
            if (target != null)
            {
                playerCombat.SetTarget(target);
            }
            playerCombat.PerformBasicAttack();
        }
    }

    public void Undo()
    {
        // 공격은 취소할 수 없음
    }
}

/// <summary>
/// 스킬 사용 명령
/// </summary>
public class UseSkillCommand : ICommand
{
    private PlayerCombat playerCombat;
    private int skillId;
    private Vector3 targetPosition;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public UseSkillCommand(PlayerCombat playerCombat, int skillId, Vector3 targetPosition = default)
    {
        this.playerCombat = playerCombat;
        this.skillId = skillId;
        this.targetPosition = targetPosition;
        CanUndo = false; // 스킬 사용은 취소 불가
        Description = $"스킬 사용: ID {skillId}";
    }

    public void Execute()
    {
        if (playerCombat != null)
        {
            var result = playerCombat.UseActiveSkill(skillId);
            if (result.code != 0)
            {
                Debug.LogWarning($"스킬 사용 실패: {result.msg}");
            }
        }
    }

    public void Undo()
    {
        // 스킬 사용은 취소할 수 없음
    }
}

/// <summary>
/// 장비 착용 명령
/// </summary>
public class EquipItemCommand : ICommand
{
    private PlayerEquipment playerEquipment;
    private IEquipmentItem newItem;
    private IEquipmentItem previousItem;
    private EquipmentSlot slot;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public EquipItemCommand(PlayerEquipment playerEquipment, IEquipmentItem item)
    {
        this.playerEquipment = playerEquipment;
        this.newItem = item;
        this.slot = item.GetEquipmentSlot();
        this.previousItem = playerEquipment.GetEquippedItem(slot);
        CanUndo = true;
        Description = $"장비 착용: {item.GetItemName()} (슬롯: {slot})";
    }

    public void Execute()
    {
        if (playerEquipment != null && newItem != null)
        {
            playerEquipment.EquipItem(newItem);
        }
    }

    public void Undo()
    {
        if (playerEquipment != null)
        {
            if (previousItem != null)
            {
                playerEquipment.EquipItem(previousItem);
            }
            else
            {
                playerEquipment.UnequipItem(slot);
            }
        }
    }
}

/// <summary>
/// 장비 해제 명령
/// </summary>
public class UnequipItemCommand : ICommand
{
    private PlayerEquipment playerEquipment;
    private EquipmentSlot slot;
    private IEquipmentItem previousItem;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public UnequipItemCommand(PlayerEquipment playerEquipment, EquipmentSlot slot)
    {
        this.playerEquipment = playerEquipment;
        this.slot = slot;
        this.previousItem = playerEquipment.GetEquippedItem(slot);
        CanUndo = previousItem != null;
        Description = $"장비 해제: 슬롯 {slot}";
    }

    public void Execute()
    {
        if (playerEquipment != null)
        {
            playerEquipment.UnequipItem(slot);
        }
    }

    public void Undo()
    {
        if (playerEquipment != null && previousItem != null)
        {
            playerEquipment.EquipItem(previousItem);
        }
    }
}

/// <summary>
/// 점프 명령
/// </summary>
public class JumpCommand : ICommand
{
    private PlayerController playerController;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public JumpCommand(PlayerController playerController)
    {
        this.playerController = playerController;
        CanUndo = false; // 점프는 취소 불가
        Description = "점프";
    }

    public void Execute()
    {
        if (playerController != null)
        {
            playerController.Jump();
        }
    }

    public void Undo()
    {
        // 점프는 취소할 수 없음
    }
}

/// <summary>
/// 아이템 사용 명령
/// </summary>
public class UseItemCommand : ICommand
{
    private int itemId;
    private int quantity;
    private PlayerStats playerStats;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public UseItemCommand(int itemId, int quantity, PlayerStats playerStats)
    {
        this.itemId = itemId;
        this.quantity = quantity;
        this.playerStats = playerStats;
        CanUndo = false; // 아이템 사용은 일반적으로 취소 불가
        Description = $"아이템 사용: ID {itemId}, 수량 {quantity}";
    }

    public void Execute()
    {
        // 실제 아이템 사용 로직 구현 예정
        // 예: 포션 사용 시 체력 회복
        if (itemId == 1001) // 체력 포션 예시
        {
            playerStats?.ModifyHealth(50f * quantity);
        }
    }

    public void Undo()
    {
        // 아이템 사용은 취소할 수 없음
    }
}