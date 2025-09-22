using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

/// <summary>
/// Unity Events 시스템
/// Inspector에서 설정 가능한 이벤트 시스템을 제공합니다.
/// </summary>
public class UnityEventSystem : MonoBehaviour
{
    [Header("=== 플레이어 이벤트 ===")]
    [Space(5)]

    [Header("체력 관련")]
    public HealthChangedEvent OnHealthChanged;
    public UnityEvent OnPlayerDeath;
    public UnityEvent OnPlayerRevive;
    public HealthThresholdEvent OnHealthLow;

    [Header("레벨 관련")]
    public LevelChangedEvent OnLevelUp;
    public ExperienceGainedEvent OnExperienceGained;

    [Header("전투 관련")]
    public DamageDealtEvent OnDamageDealt;
    public SkillUsedEvent OnSkillUsed;
    public UnityEvent OnCombatStart;
    public UnityEvent OnCombatEnd;

    [Header("=== 게임 이벤트 ===")]
    [Space(5)]

    [Header("상태 변화")]
    public UnityEvent OnGameStart;
    public UnityEvent OnGamePause;
    public UnityEvent OnGameResume;
    public UnityEvent OnGameOver;

    [Header("아이템 관련")]
    public ItemObtainedEvent OnItemObtained;
    public ItemUsedEvent OnItemUsed;
    public EquipmentChangedEvent OnEquipmentChanged;

    [Header("경제 시스템")]
    public WealthChangedEvent OnGoldChanged;
    public WealthChangedEvent OnDiamondChanged;
    public PurchaseEvent OnItemPurchased;

    [Header("=== UI 이벤트 ===")]
    [Space(5)]

    [Header("메뉴 관련")]
    public UnityEvent OnMenuOpen;
    public UnityEvent OnMenuClose;
    public UnityEvent OnSettingsOpen;

    [Header("알림")]
    public NotificationEvent OnShowNotification;
    public PopupEvent OnShowPopup;

    // 싱글톤 인스턴스
    private static UnityEventSystem _instance;
    public static UnityEventSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<UnityEventSystem>();
                if (_instance == null)
                {
                    GameObject eventSystem = new GameObject("UnityEventSystem");
                    _instance = eventSystem.AddComponent<UnityEventSystem>();
                    DontDestroyOnLoad(eventSystem);
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            SetupEventListeners();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 이벤트 리스너 설정
    /// </summary>
    private void SetupEventListeners()
    {
        // GameEventManager와 연동
        var gameEventManager = GameEventManager.Instance;

        // 플레이어 체력 변경 이벤트 연결
        gameEventManager.RegisterListener<PlayerHealthChangedEvent>(this);

        // 플레이어 레벨업 이벤트 연결
        gameEventManager.RegisterListener<PlayerLevelUpEvent>(this);

        // 장비 변경 이벤트 연결
        gameEventManager.RegisterListener<EquipmentEquippedEvent>(this);

        Debug.Log("Unity Event System 이벤트 리스너 설정 완료");
    }

    #region 플레이어 이벤트 트리거 메서드

    /// <summary>
    /// 체력 변경 이벤트 발생
    /// </summary>
    public void TriggerHealthChanged(float currentHealth, float maxHealth)
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // 체력이 낮을 때 추가 이벤트
        float healthRatio = maxHealth > 0 ? currentHealth / maxHealth : 0f;
        if (healthRatio <= 0.3f)
        {
            OnHealthLow?.Invoke(healthRatio);
        }

        // 죽음 이벤트
        if (currentHealth <= 0)
        {
            OnPlayerDeath?.Invoke();
        }
    }

    /// <summary>
    /// 레벨업 이벤트 발생
    /// </summary>
    public void TriggerLevelUp(int newLevel, int previousLevel)
    {
        OnLevelUp?.Invoke(newLevel, previousLevel);
    }

    /// <summary>
    /// 경험치 획득 이벤트 발생
    /// </summary>
    public void TriggerExperienceGained(long expGained, long currentExp)
    {
        OnExperienceGained?.Invoke(expGained, currentExp);
    }

    /// <summary>
    /// 데미지 이벤트 발생
    /// </summary>
    public void TriggerDamageDealt(float damage, bool isCritical, string targetName)
    {
        OnDamageDealt?.Invoke(damage, isCritical, targetName);
    }

    /// <summary>
    /// 스킬 사용 이벤트 발생
    /// </summary>
    public void TriggerSkillUsed(int skillId, string skillName)
    {
        OnSkillUsed?.Invoke(skillId, skillName);
    }

    /// <summary>
    /// 플레이어 부활 이벤트 발생
    /// </summary>
    public void TriggerPlayerRevive()
    {
        OnPlayerRevive?.Invoke();
    }

    #endregion

    #region 게임 이벤트 트리거 메서드

    /// <summary>
    /// 게임 시작 이벤트 발생
    /// </summary>
    public void TriggerGameStart()
    {
        OnGameStart?.Invoke();
    }

    /// <summary>
    /// 게임 일시정지 이벤트 발생
    /// </summary>
    public void TriggerGamePause()
    {
        OnGamePause?.Invoke();
    }

    /// <summary>
    /// 게임 재개 이벤트 발생
    /// </summary>
    public void TriggerGameResume()
    {
        OnGameResume?.Invoke();
    }

    /// <summary>
    /// 게임 오버 이벤트 발생
    /// </summary>
    public void TriggerGameOver()
    {
        OnGameOver?.Invoke();
    }

    /// <summary>
    /// 아이템 획득 이벤트 발생
    /// </summary>
    public void TriggerItemObtained(int itemId, string itemName, int quantity)
    {
        OnItemObtained?.Invoke(itemId, itemName, quantity);
    }

    /// <summary>
    /// 아이템 사용 이벤트 발생
    /// </summary>
    public void TriggerItemUsed(int itemId, string itemName)
    {
        OnItemUsed?.Invoke(itemId, itemName);
    }

    /// <summary>
    /// 장비 변경 이벤트 발생
    /// </summary>
    public void TriggerEquipmentChanged(int equipmentId, string equipmentName, bool equipped)
    {
        OnEquipmentChanged?.Invoke(equipmentId, equipmentName, equipped);
    }

    /// <summary>
    /// 골드 변경 이벤트 발생
    /// </summary>
    public void TriggerGoldChanged(long newAmount, long change)
    {
        OnGoldChanged?.Invoke(newAmount, change);
    }

    /// <summary>
    /// 다이아몬드 변경 이벤트 발생
    /// </summary>
    public void TriggerDiamondChanged(long newAmount, long change)
    {
        OnDiamondChanged?.Invoke(newAmount, change);
    }

    /// <summary>
    /// 구매 이벤트 발생
    /// </summary>
    public void TriggerItemPurchased(int itemId, string itemName, long cost)
    {
        OnItemPurchased?.Invoke(itemId, itemName, cost);
    }

    #endregion

    #region UI 이벤트 트리거 메서드

    /// <summary>
    /// 알림 표시 이벤트 발생
    /// </summary>
    public void TriggerShowNotification(string message, float duration)
    {
        OnShowNotification?.Invoke(message, duration);
    }

    /// <summary>
    /// 팝업 표시 이벤트 발생
    /// </summary>
    public void TriggerShowPopup(string title, string message, string buttonText)
    {
        OnShowPopup?.Invoke(title, message, buttonText);
    }

    /// <summary>
    /// 메뉴 열기 이벤트 발생
    /// </summary>
    public void TriggerMenuOpen()
    {
        OnMenuOpen?.Invoke();
    }

    /// <summary>
    /// 메뉴 닫기 이벤트 발생
    /// </summary>
    public void TriggerMenuClose()
    {
        OnMenuClose?.Invoke();
    }

    /// <summary>
    /// 설정 열기 이벤트 발생
    /// </summary>
    public void TriggerSettingsOpen()
    {
        OnSettingsOpen?.Invoke();
    }

    #endregion

    #region GameEventManager 이벤트 핸들러

    /// <summary>
    /// 플레이어 체력 변경 이벤트 핸들러
    /// </summary>
    public void OnEventReceived(PlayerHealthChangedEvent healthEvent)
    {
        TriggerHealthChanged(healthEvent.CurrentHealth, healthEvent.MaxHealth);
    }

    /// <summary>
    /// 플레이어 레벨업 이벤트 핸들러
    /// </summary>
    public void OnEventReceived(PlayerLevelUpEvent levelEvent)
    {
        TriggerLevelUp(levelEvent.NewLevel, levelEvent.PreviousLevel);
    }

    /// <summary>
    /// 장비 착용 이벤트 핸들러
    /// </summary>
    public void OnEventReceived(EquipmentEquippedEvent equipEvent)
    {
        TriggerEquipmentChanged(equipEvent.ItemId, equipEvent.ItemName, true);
    }

    #endregion

    /// <summary>
    /// 전투 시작 이벤트 발생
    /// </summary>
    public void TriggerCombatStart()
    {
        OnCombatStart?.Invoke();
    }

    /// <summary>
    /// 전투 종료 이벤트 발생
    /// </summary>
    public void TriggerCombatEnd()
    {
        OnCombatEnd?.Invoke();
    }

    private void OnDestroy()
    {
        // 이벤트 리스너 해제
        var gameEventManager = GameEventManager.Instance;
        if (gameEventManager != null)
        {
            gameEventManager.UnregisterListener<PlayerHealthChangedEvent>(this);
            gameEventManager.UnregisterListener<PlayerLevelUpEvent>(this);
            gameEventManager.UnregisterListener<EquipmentEquippedEvent>(this);
        }
    }
}

#region Custom Unity Events

/// <summary>
/// 체력 변경 이벤트
/// </summary>
[Serializable]
public class HealthChangedEvent : UnityEvent<float, float> { }

/// <summary>
/// 체력 임계값 이벤트
/// </summary>
[Serializable]
public class HealthThresholdEvent : UnityEvent<float> { }

/// <summary>
/// 레벨 변경 이벤트
/// </summary>
[Serializable]
public class LevelChangedEvent : UnityEvent<int, int> { }

/// <summary>
/// 경험치 획득 이벤트
/// </summary>
[Serializable]
public class ExperienceGainedEvent : UnityEvent<long, long> { }

/// <summary>
/// 데미지 이벤트
/// </summary>
[Serializable]
public class DamageDealtEvent : UnityEvent<float, bool, string> { }

/// <summary>
/// 스킬 사용 이벤트
/// </summary>
[Serializable]
public class SkillUsedEvent : UnityEvent<int, string> { }

/// <summary>
/// 아이템 획득 이벤트
/// </summary>
[Serializable]
public class ItemObtainedEvent : UnityEvent<int, string, int> { }

/// <summary>
/// 아이템 사용 이벤트
/// </summary>
[Serializable]
public class ItemUsedEvent : UnityEvent<int, string> { }

/// <summary>
/// 장비 변경 이벤트
/// </summary>
[Serializable]
public class EquipmentChangedEvent : UnityEvent<int, string, bool> { }

/// <summary>
/// 재화 변경 이벤트
/// </summary>
[Serializable]
public class WealthChangedEvent : UnityEvent<long, long> { }

/// <summary>
/// 구매 이벤트
/// </summary>
[Serializable]
public class PurchaseEvent : UnityEvent<int, string, long> { }

/// <summary>
/// 알림 이벤트
/// </summary>
[Serializable]
public class NotificationEvent : UnityEvent<string, float> { }

/// <summary>
/// 팝업 이벤트
/// </summary>
[Serializable]
public class PopupEvent : UnityEvent<string, string, string> { }

#endregion