using UnityEngine;
using System;

/// <summary>
/// 플레이어 전투 시스템
/// 공격, 스킬 사용, 피해 처리 등의 전투 관련 기능을 담당합니다.
/// </summary>
public class PlayerCombat : MonoBehaviour, IPlayerCombat
{
    [Header("전투 설정")]
    public float baseAttackDamage = 10f;
    public float baseAttackRange = 50f;
    public float attackSpeed = 1f;
    public int maxTargets = 3;

    [Header("스킬 설정")]
    public int maxActiveSlots = 4;
    public float globalCooldownTime = 0.5f;

    // 컴포넌트 참조
    private Player player;
    private PlayerStats playerStats;
    private PlayerController playerController;
    private PlayerAnimation playerAnimation;

    // 전투 상태
    private float lastAttackTime;
    private float lastSkillTime;
    private bool isInCombat;
    private Transform currentTarget;

    // 이벤트
    public event Action<Deal> OnDamageDealt;
    public event Action<float> OnDamageTaken;
    public event Action<int> OnActiveSkillUsed;
    public event Action OnCombatStart;
    public event Action OnCombatEnd;

    private void Awake()
    {
        InitializeComponents();
    }

    private void Start()
    {
        SetupEventListeners();
    }

    /// <summary>
    /// 컴포넌트 초기화
    /// </summary>
    private void InitializeComponents()
    {
        player = GetComponent<Player>();
        playerStats = GetComponent<PlayerStats>();
        playerController = GetComponent<PlayerController>();
        playerAnimation = GetComponent<PlayerAnimation>();
    }

    /// <summary>
    /// 이벤트 리스너 설정
    /// </summary>
    private void SetupEventListeners()
    {
        if (playerController != null)
        {
            playerController.OnAttack += HandleAttackInput;
        }

        if (playerStats != null)
        {
            playerStats.OnHealthChanged += HandleHealthChange;
        }
    }

    /// <summary>
    /// 공격 입력 처리
    /// </summary>
    private void HandleAttackInput()
    {
        if (CanPerformAttack())
        {
            PerformBasicAttack();
        }
    }

    /// <summary>
    /// 체력 변화 처리
    /// </summary>
    private void HandleHealthChange(float currentHealth, float maxHealth)
    {
        if (currentHealth <= 0 && isInCombat)
        {
            EndCombat();
        }
    }

    /// <summary>
    /// 기본 공격 수행
    /// </summary>
    public void PerformBasicAttack()
    {
        if (!CanPerformAttack()) return;

        lastAttackTime = Time.time;

        // 타겟 탐지
        var targets = FindTargetsInRange();

        if (targets.Length > 0)
        {
            StartCombat();

            foreach (var target in targets)
            {
                Deal damage = CreateDamageDealer();
                ApplyDamageToTarget(target, damage);
            }

            // 애니메이션 트리거
            if (playerAnimation != null)
            {
                playerAnimation.ChangeAnimationState("attack");
            }

            OnDamageDealt?.Invoke(CreateDamageDealer());
        }
    }

    /// <summary>
    /// 액티브 스킬 사용
    /// </summary>
    public ErrMsg UseActiveSkill(int skillId)
    {
        // 쿨다운 확인
        if (Time.time - lastSkillTime < globalCooldownTime)
        {
            return new ErrMsg { code = 1, msg = "스킬이 쿨다운 중입니다." };
        }

        // 플레이어 상태 확인
        if (!playerStats.IsAlive())
        {
            return new ErrMsg { code = 2, msg = "플레이어가 죽은 상태입니다." };
        }

        // 마나 확인 (필요시)
        float requiredMana = GetSkillManaCost(skillId);
        if (playerStats.currentMana < requiredMana)
        {
            return new ErrMsg { code = 3, msg = "마나가 부족합니다." };
        }

        // 스킬 실행
        lastSkillTime = Time.time;
        playerStats.ModifyMana(-requiredMana);

        ExecuteActiveSkill(skillId);
        OnActiveSkillUsed?.Invoke(skillId);

        return new ErrMsg { code = 0, msg = "성공" };
    }

    /// <summary>
    /// 피해 받기
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (!playerStats.IsAlive()) return;

        float actualDamage = CalculateIncomingDamage(damage);
        playerStats.ModifyHealth(-actualDamage);

        // 피해 애니메이션
        if (playerAnimation != null)
        {
            playerAnimation.ChangeAnimationState("damaged");
        }

        OnDamageTaken?.Invoke(actualDamage);

        if (!isInCombat)
        {
            StartCombat();
        }
    }

    /// <summary>
    /// 공격 가능 여부 확인
    /// </summary>
    private bool CanPerformAttack()
    {
        return playerStats.IsAlive() &&
               Time.time - lastAttackTime >= (1f / attackSpeed);
    }

    /// <summary>
    /// 범위 내 적 탐지
    /// </summary>
    private Transform[] FindTargetsInRange()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, baseAttackRange);
        var targets = new System.Collections.Generic.List<Transform>();

        foreach (var collider in colliders)
        {
            if (collider.CompareTag("Enemy") && targets.Count < maxTargets)
            {
                targets.Add(collider.transform);
            }
        }

        return targets.ToArray();
    }

    /// <summary>
    /// 데미지 딜러 생성
    /// </summary>
    private Deal CreateDamageDealer()
    {
        Deal deal = new Deal
        {
            damage = CalculateFinalDamage(),
            isCritical = RollCriticalHit(),
            damageType = DamageType.Physical
        };

        if (deal.isCritical)
        {
            deal.damage *= GetCriticalMultiplier();
        }

        return deal;
    }

    /// <summary>
    /// 최종 데미지 계산
    /// </summary>
    private float CalculateFinalDamage()
    {
        float finalDamage = baseAttackDamage;

        // 장비 공격력 추가
        if (player != null)
        {
            finalDamage += player.attack;
        }

        // 기타 버프/디버프 적용
        // 버프 시스템 추가 예정

        return finalDamage;
    }

    /// <summary>
    /// 치명타 여부 확인
    /// </summary>
    private bool RollCriticalHit()
    {
        float criticalRate = playerStats?.criticalRate ?? 0.1f;
        return UnityEngine.Random.Range(0f, 1f) < criticalRate;
    }

    /// <summary>
    /// 치명타 배율 가져오기
    /// </summary>
    private float GetCriticalMultiplier()
    {
        return playerStats?.criticalDamage ?? 1.5f;
    }

    /// <summary>
    /// 들어오는 데미지 계산
    /// </summary>
    private float CalculateIncomingDamage(float rawDamage)
    {
        float defense = player?.defence ?? 0f;
        float reducedDamage = Mathf.Max(1f, rawDamage - defense);
        return reducedDamage;
    }

    /// <summary>
    /// 타겟에게 데미지 적용
    /// </summary>
    private void ApplyDamageToTarget(Transform target, Deal damage)
    {
        // 적 컴포넌트에 데미지 전달
        var enemy = target.GetComponent<Monster>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage.damage);
        }
    }

    /// <summary>
    /// 액티브 스킬 실행
    /// </summary>
    private void ExecuteActiveSkill(int skillId)
    {
        // Player.cs의 ExecuteActive 로직 적용 예정
        // 스킬별 실행 로직 구현 예정
    }

    /// <summary>
    /// 스킬 마나 비용 가져오기
    /// </summary>
    private float GetSkillManaCost(int skillId)
    {
        // 스킬 데이터에서 마나 비용 조회 예정
        return 10f; // 임시값
    }

    /// <summary>
    /// 전투 시작
    /// </summary>
    private void StartCombat()
    {
        if (!isInCombat)
        {
            isInCombat = true;
            OnCombatStart?.Invoke();
        }
    }

    /// <summary>
    /// 전투 종료
    /// </summary>
    private void EndCombat()
    {
        if (isInCombat)
        {
            isInCombat = false;
            currentTarget = null;
            OnCombatEnd?.Invoke();
        }
    }

    /// <summary>
    /// 타겟 설정
    /// </summary>
    public void SetTarget(Transform target)
    {
        currentTarget = target;
    }

    /// <summary>
    /// 현재 타겟 가져오기
    /// </summary>
    public Transform GetCurrentTarget()
    {
        return currentTarget;
    }

    /// <summary>
    /// 전투 중 여부
    /// </summary>
    public bool IsInCombat()
    {
        return isInCombat;
    }

    private void OnDestroy()
    {
        // 이벤트 리스너 정리
        if (playerController != null)
        {
            playerController.OnAttack -= HandleAttackInput;
        }

        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= HandleHealthChange;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 공격 범위 표시
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, baseAttackRange);
    }
}

/// <summary>
/// 데미지 타입 열거형
/// </summary>
public enum DamageType
{
    Physical,
    Magical,
    True
}