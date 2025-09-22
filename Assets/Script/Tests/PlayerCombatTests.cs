using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;

/// <summary>
/// PlayerCombat 클래스에 대한 Unit Test
/// </summary>
public class PlayerCombatTests
{
    private GameObject testPlayerObject;
    private PlayerCombat playerCombat;
    private PlayerStats playerStats;
    private PlayerController playerController;

    /// <summary>
    /// 각 테스트 전에 실행되는 설정
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testPlayerObject = new GameObject("TestPlayer");

        // 필요한 컴포넌트들 추가
        playerStats = testPlayerObject.AddComponent<PlayerStats>();
        playerController = testPlayerObject.AddComponent<PlayerController>();
        playerCombat = testPlayerObject.AddComponent<PlayerCombat>();

        // 기본값 설정
        playerStats.maxHealth = 100f;
        playerStats.maxMana = 50f;
        playerCombat.baseAttackDamage = 20f;
        playerCombat.baseAttackRange = 50f;
        playerCombat.attackSpeed = 1f;
    }

    /// <summary>
    /// 각 테스트 후에 실행되는 정리
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        if (testPlayerObject != null)
        {
            Object.DestroyImmediate(testPlayerObject);
        }
    }

    /// <summary>
    /// 기본 공격 테스트
    /// </summary>
    [Test]
    public void PerformBasicAttack_WhenPlayerAlive_ExecutesSuccessfully()
    {
        // Arrange
        bool attackEventTriggered = false;
        playerCombat.OnDamageDealt += (deal) =>
        {
            attackEventTriggered = true;
        };

        // Act
        playerCombat.PerformBasicAttack();

        // Assert
        // 실제 타겟이 없어도 공격 로직은 실행되어야 함
        Assert.IsTrue(attackEventTriggered, "공격 이벤트가 발생해야 합니다.");
    }

    /// <summary>
    /// 죽은 상태에서 공격 불가 테스트
    /// </summary>
    [Test]
    public void PerformBasicAttack_WhenPlayerDead_DoesNotAttack()
    {
        // Arrange
        playerStats.ModifyHealth(-100f); // 플레이어를 죽임
        bool attackEventTriggered = false;
        playerCombat.OnDamageDealt += (deal) =>
        {
            attackEventTriggered = true;
        };

        // Act
        playerCombat.PerformBasicAttack();

        // Assert
        Assert.IsFalse(attackEventTriggered, "죽은 상태에서는 공격 이벤트가 발생하지 않아야 합니다.");
    }

    /// <summary>
    /// 공격 쿨다운 테스트
    /// </summary>
    [Test]
    public void PerformBasicAttack_RespectsCooldown()
    {
        // Arrange
        playerCombat.attackSpeed = 2f; // 초당 2회 공격 (0.5초 쿨다운)
        int attackCount = 0;
        playerCombat.OnDamageDealt += (deal) =>
        {
            attackCount++;
        };

        // Act
        playerCombat.PerformBasicAttack(); // 첫 번째 공격
        playerCombat.PerformBasicAttack(); // 즉시 두 번째 공격 시도

        // Assert
        Assert.AreEqual(1, attackCount, "쿨다운 중에는 추가 공격이 불가능해야 합니다.");
    }

    /// <summary>
    /// 액티브 스킬 사용 성공 테스트
    /// </summary>
    [Test]
    public void UseActiveSkill_WithValidSkill_ReturnsSuccess()
    {
        // Arrange
        int skillId = 1001;
        bool skillEventTriggered = false;
        playerCombat.OnActiveSkillUsed += (usedSkillId) =>
        {
            skillEventTriggered = true;
        };

        // Act
        ErrMsg result = playerCombat.UseActiveSkill(skillId);

        // Assert
        Assert.AreEqual(0, result.code, "유효한 스킬 사용은 성공해야 합니다.");
        Assert.IsTrue(skillEventTriggered, "스킬 사용 이벤트가 발생해야 합니다.");
    }

    /// <summary>
    /// 글로벌 쿨다운 중 스킬 사용 실패 테스트
    /// </summary>
    [Test]
    public void UseActiveSkill_DuringGlobalCooldown_ReturnsCooldownError()
    {
        // Arrange
        int skillId = 1001;
        playerCombat.globalCooldownTime = 1f;

        // Act
        ErrMsg firstResult = playerCombat.UseActiveSkill(skillId);
        ErrMsg secondResult = playerCombat.UseActiveSkill(skillId); // 즉시 재사용 시도

        // Assert
        Assert.AreEqual(0, firstResult.code, "첫 번째 스킬 사용은 성공해야 합니다.");
        Assert.AreEqual(1, secondResult.code, "쿨다운 중 스킬 사용은 실패해야 합니다.");
        Assert.IsTrue(secondResult.msg.Contains("쿨다운"), "쿨다운 관련 메시지가 포함되어야 합니다.");
    }

    /// <summary>
    /// 죽은 상태에서 스킬 사용 실패 테스트
    /// </summary>
    [Test]
    public void UseActiveSkill_WhenPlayerDead_ReturnsDeadError()
    {
        // Arrange
        playerStats.ModifyHealth(-100f); // 플레이어를 죽임
        int skillId = 1001;

        // Act
        ErrMsg result = playerCombat.UseActiveSkill(skillId);

        // Assert
        Assert.AreEqual(2, result.code, "죽은 상태에서 스킬 사용은 실패해야 합니다.");
        Assert.IsTrue(result.msg.Contains("죽은"), "죽음 관련 메시지가 포함되어야 합니다.");
    }

    /// <summary>
    /// 마나 부족 시 스킬 사용 실패 테스트
    /// </summary>
    [Test]
    public void UseActiveSkill_InsufficientMana_ReturnsInsufficientManaError()
    {
        // Arrange
        playerStats.ModifyMana(-50f); // 마나를 0으로 만듦
        int skillId = 1001;

        // Act
        ErrMsg result = playerCombat.UseActiveSkill(skillId);

        // Assert
        Assert.AreEqual(3, result.code, "마나 부족 시 스킬 사용은 실패해야 합니다.");
        Assert.IsTrue(result.msg.Contains("마나"), "마나 관련 메시지가 포함되어야 합니다.");
    }

    /// <summary>
    /// 피해 받기 테스트
    /// </summary>
    [Test]
    public void TakeDamage_ReducesHealthCorrectly()
    {
        // Arrange
        float initialHealth = playerStats.currentHealth;
        float damage = 30f;
        bool damageEventTriggered = false;
        float receivedDamage = 0f;

        playerCombat.OnDamageTaken += (actualDamage) =>
        {
            damageEventTriggered = true;
            receivedDamage = actualDamage;
        };

        // Act
        playerCombat.TakeDamage(damage);

        // Assert
        Assert.Less(playerStats.currentHealth, initialHealth, "체력이 감소해야 합니다.");
        Assert.IsTrue(damageEventTriggered, "피해 받기 이벤트가 발생해야 합니다.");
        Assert.Greater(receivedDamage, 0, "실제 받은 피해가 0보다 커야 합니다.");
    }

    /// <summary>
    /// 죽은 상태에서 피해 받기 무시 테스트
    /// </summary>
    [Test]
    public void TakeDamage_WhenPlayerDead_IgnoresDamage()
    {
        // Arrange
        playerStats.ModifyHealth(-100f); // 플레이어를 죽임
        float damage = 50f;
        bool damageEventTriggered = false;

        playerCombat.OnDamageTaken += (actualDamage) =>
        {
            damageEventTriggered = true;
        };

        // Act
        playerCombat.TakeDamage(damage);

        // Assert
        Assert.IsFalse(damageEventTriggered, "죽은 상태에서는 피해 이벤트가 발생하지 않아야 합니다.");
        Assert.AreEqual(0f, playerStats.currentHealth, "체력이 0에서 변하지 않아야 합니다.");
    }

    /// <summary>
    /// 전투 시작 이벤트 테스트
    /// </summary>
    [Test]
    public void TakeDamage_WhenNotInCombat_TriggersCombatStartEvent()
    {
        // Arrange
        bool combatStartTriggered = false;
        playerCombat.OnCombatStart += () =>
        {
            combatStartTriggered = true;
        };

        // Act
        playerCombat.TakeDamage(10f);

        // Assert
        Assert.IsTrue(combatStartTriggered, "전투 중이 아닐 때 피해를 받으면 전투 시작 이벤트가 발생해야 합니다.");
        Assert.IsTrue(playerCombat.IsInCombat(), "전투 상태가 되어야 합니다.");
    }

    /// <summary>
    /// 타겟 설정 및 가져오기 테스트
    /// </summary>
    [Test]
    public void SetTarget_AndGetCurrentTarget_WorksCorrectly()
    {
        // Arrange
        GameObject targetObject = new GameObject("TestTarget");
        Transform target = targetObject.transform;

        // Act
        playerCombat.SetTarget(target);
        Transform currentTarget = playerCombat.GetCurrentTarget();

        // Assert
        Assert.AreEqual(target, currentTarget, "설정한 타겟과 가져온 타겟이 일치해야 합니다.");

        // Cleanup
        Object.DestroyImmediate(targetObject);
    }

    /// <summary>
    /// 전투 상태 확인 테스트
    /// </summary>
    [Test]
    public void IsInCombat_InitiallyFalse()
    {
        // Assert
        Assert.IsFalse(playerCombat.IsInCombat(), "초기에는 전투 상태가 아니어야 합니다.");
    }
}