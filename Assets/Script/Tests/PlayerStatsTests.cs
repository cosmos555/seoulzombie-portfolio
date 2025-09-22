using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;

/// <summary>
/// PlayerStats 클래스에 대한 Unit Test
/// </summary>
public class PlayerStatsTests
{
    private GameObject testGameObject;
    private PlayerStats playerStats;

    /// <summary>
    /// 각 테스트 전에 실행되는 설정
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testGameObject = new GameObject("TestPlayer");
        playerStats = testGameObject.AddComponent<PlayerStats>();

        // 기본값 설정
        playerStats.maxHealth = 100f;
        playerStats.maxMana = 50f;
    }

    /// <summary>
    /// 각 테스트 후에 실행되는 정리
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        if (testGameObject != null)
        {
            Object.DestroyImmediate(testGameObject);
        }
    }

    /// <summary>
    /// 초기화 테스트
    /// </summary>
    [Test]
    public void PlayerStats_InitializeCorrectly()
    {
        // Act
        playerStats.Start();

        // Assert
        Assert.AreEqual(100f, playerStats.currentHealth, "초기 체력이 최대 체력과 같아야 합니다.");
        Assert.AreEqual(50f, playerStats.currentMana, "초기 마나가 최대 마나와 같아야 합니다.");
        Assert.IsTrue(playerStats.IsAlive(), "플레이어가 살아있어야 합니다.");
    }

    /// <summary>
    /// 체력 증가 테스트
    /// </summary>
    [Test]
    public void ModifyHealth_IncreaseHealth_WorksCorrectly()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyHealth(-30f); // 체력을 70으로 감소
        bool eventTriggered = false;
        float receivedCurrentHealth = 0f;
        float receivedMaxHealth = 0f;

        playerStats.OnHealthChanged += (current, max) =>
        {
            eventTriggered = true;
            receivedCurrentHealth = current;
            receivedMaxHealth = max;
        };

        // Act
        playerStats.ModifyHealth(20f);

        // Assert
        Assert.AreEqual(90f, playerStats.currentHealth, "체력이 올바르게 증가해야 합니다.");
        Assert.IsTrue(eventTriggered, "체력 변경 이벤트가 발생해야 합니다.");
        Assert.AreEqual(90f, receivedCurrentHealth, "이벤트에서 현재 체력이 올바르게 전달되어야 합니다.");
        Assert.AreEqual(100f, receivedMaxHealth, "이벤트에서 최대 체력이 올바르게 전달되어야 합니다.");
    }

    /// <summary>
    /// 체력 감소 테스트
    /// </summary>
    [Test]
    public void ModifyHealth_DecreaseHealth_WorksCorrectly()
    {
        // Arrange
        playerStats.Start();

        // Act
        playerStats.ModifyHealth(-25f);

        // Assert
        Assert.AreEqual(75f, playerStats.currentHealth, "체력이 올바르게 감소해야 합니다.");
        Assert.IsTrue(playerStats.IsAlive(), "플레이어가 여전히 살아있어야 합니다.");
    }

    /// <summary>
    /// 체력이 최대값을 초과하지 않는지 테스트
    /// </summary>
    [Test]
    public void ModifyHealth_ExceedsMaxHealth_ClampsToMax()
    {
        // Arrange
        playerStats.Start();

        // Act
        playerStats.ModifyHealth(50f); // 100 + 50 = 150, 하지만 100으로 제한되어야 함

        // Assert
        Assert.AreEqual(100f, playerStats.currentHealth, "체력이 최대값을 초과하지 않아야 합니다.");
    }

    /// <summary>
    /// 체력이 0 이하로 떨어지지 않는지 테스트
    /// </summary>
    [Test]
    public void ModifyHealth_BelowZero_ClampsToZero()
    {
        // Arrange
        playerStats.Start();

        // Act
        playerStats.ModifyHealth(-150f); // 100 - 150 = -50, 하지만 0으로 제한되어야 함

        // Assert
        Assert.AreEqual(0f, playerStats.currentHealth, "체력이 0 이하로 떨어지지 않아야 합니다.");
        Assert.IsFalse(playerStats.IsAlive(), "플레이어가 죽어야 합니다.");
    }

    /// <summary>
    /// 마나 수정 테스트
    /// </summary>
    [Test]
    public void ModifyMana_IncreaseMana_WorksCorrectly()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyMana(-20f); // 마나를 30으로 감소
        bool eventTriggered = false;

        playerStats.OnManaChanged += (current, max) =>
        {
            eventTriggered = true;
        };

        // Act
        playerStats.ModifyMana(15f);

        // Assert
        Assert.AreEqual(45f, playerStats.currentMana, "마나가 올바르게 증가해야 합니다.");
        Assert.IsTrue(eventTriggered, "마나 변경 이벤트가 발생해야 합니다.");
    }

    /// <summary>
    /// 체력 비율 계산 테스트
    /// </summary>
    [Test]
    public void GetHealthRatio_ReturnsCorrectRatio()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyHealth(-25f); // 체력을 75로 설정

        // Act
        float ratio = playerStats.GetHealthRatio();

        // Assert
        Assert.AreEqual(0.75f, ratio, 0.01f, "체력 비율이 올바르게 계산되어야 합니다.");
    }

    /// <summary>
    /// 마나 비율 계산 테스트
    /// </summary>
    [Test]
    public void GetManaRatio_ReturnsCorrectRatio()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyMana(-10f); // 마나를 40으로 설정

        // Act
        float ratio = playerStats.GetManaRatio();

        // Assert
        Assert.AreEqual(0.8f, ratio, 0.01f, "마나 비율이 올바르게 계산되어야 합니다.");
    }

    /// <summary>
    /// 최대 체력 설정 테스트
    /// </summary>
    [Test]
    public void SetMaxHealth_UpdatesMaxAndCurrentHealth()
    {
        // Arrange
        playerStats.Start();

        // Act
        playerStats.SetMaxHealth(150f);

        // Assert
        Assert.AreEqual(150f, playerStats.maxHealth, "최대 체력이 업데이트되어야 합니다.");
        Assert.AreEqual(100f, playerStats.currentHealth, "현재 체력은 변경되지 않아야 합니다.");
    }

    /// <summary>
    /// 최대 체력을 현재 체력보다 낮게 설정할 때 테스트
    /// </summary>
    [Test]
    public void SetMaxHealth_LowerThanCurrent_AdjustsCurrentHealth()
    {
        // Arrange
        playerStats.Start();

        // Act
        playerStats.SetMaxHealth(80f);

        // Assert
        Assert.AreEqual(80f, playerStats.maxHealth, "최대 체력이 업데이트되어야 합니다.");
        Assert.AreEqual(80f, playerStats.currentHealth, "현재 체력이 새로운 최대치로 조정되어야 합니다.");
    }

    /// <summary>
    /// 완전 회복 테스트
    /// </summary>
    [Test]
    public void FullRestore_RestoresHealthAndMana()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyHealth(-40f);
        playerStats.ModifyMana(-20f);

        // Act
        playerStats.FullRestore();

        // Assert
        Assert.AreEqual(100f, playerStats.currentHealth, "체력이 완전히 회복되어야 합니다.");
        Assert.AreEqual(50f, playerStats.currentMana, "마나가 완전히 회복되어야 합니다.");
    }

    /// <summary>
    /// 생존 상태 테스트
    /// </summary>
    [Test]
    public void IsAlive_ReturnsTrueWhenHealthAboveZero()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyHealth(-99f); // 체력을 1로 설정

        // Act & Assert
        Assert.IsTrue(playerStats.IsAlive(), "체력이 0보다 크면 살아있어야 합니다.");
    }

    /// <summary>
    /// 사망 상태 테스트
    /// </summary>
    [Test]
    public void IsAlive_ReturnsFalseWhenHealthIsZero()
    {
        // Arrange
        playerStats.Start();
        playerStats.ModifyHealth(-100f); // 체력을 0으로 설정

        // Act & Assert
        Assert.IsFalse(playerStats.IsAlive(), "체력이 0이면 죽은 상태여야 합니다.");
    }

    /// <summary>
    /// 이벤트 발생 테스트 (체력 변경시에만)
    /// </summary>
    [Test]
    public void OnHealthChanged_OnlyTriggersWhenHealthActuallyChanges()
    {
        // Arrange
        playerStats.Start();
        int eventCount = 0;

        playerStats.OnHealthChanged += (current, max) =>
        {
            eventCount++;
        };

        // Act
        playerStats.ModifyHealth(0f); // 변화 없음
        playerStats.ModifyHealth(10f); // 변화 있음 (하지만 최대치로 제한)
        playerStats.ModifyHealth(-10f); // 변화 있음

        // Assert
        Assert.AreEqual(1, eventCount, "실제로 체력이 변경될 때만 이벤트가 발생해야 합니다.");
    }
}