using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerEquipment))]
[RequireComponent(typeof(PlayerAnimation))]
public class Player : Actor
{
    // 게임플레이 상수
    private const int DEFAULT_RANGE = 50;
    private const float ANIMATION_SPEED = 600f;
    private const float MOVE_THRESHOLD = 10f;
    private const int ATTACK_COOLTIME_RESET = 1000;
    private const float LONG_DISTANCE_THRESHOLD = 1000f;
    private const float SHOT_TARGET_COOLDOWN = 1000f;
    private const float ANIMATION_WAIT_MULTIPLIER = 0.4f;

    [Header("Player Configuration")]
    public bool player = false;
    public int attackCount = 1;
    public int attackType = 1;
    public int defaultRange = DEFAULT_RANGE;

    [Header("Visual Components")]
    [SerializeField] private GameObject[] maleBody, femaleBody;
    [SerializeField] private TextMeshPro nameText;
    [SerializeField] private GameObject aim;
    [SerializeField] private GameObject light;
    [SerializeField] private Animator upperBody, lowerBody, arm, head;
    [SerializeField] private CircleCollider2D collision;

    [Header("Equipment")]
    public Weapon weapon;
    public Weapon defaultWeapon;
    public Animator[] equipAnim;
    public Equip equip;
    public Equip equipSkin;

    // 플레이어 시스템 컴포넌트들
    private PlayerStats playerStats;
    private PlayerCombat playerCombat;
    private PlayerController playerController;
    private PlayerEquipment playerEquipment;
    private PlayerAnimation playerAnimation;

    // 플레이어 상태
    private bool death = false;
    private bool _active = false;
    private bool _attack = false;
    private int _attackRapid = 0;
    private float animSpeed = ANIMATION_SPEED;
    private float motionStartTime = 0f;
    private float motionTime = 0f;
    private float motionEndTime = 0f;
    private bool shotTarget = false;
    private float shotTargetTime = 0f;
    private bool fixedTarget = false;
    private Equip equipActive;

    // 스탯 프로퍼티
    public float hp => playerStats?.currentHealth ?? base.hp;
    public float mp => playerStats?.currentMana ?? base.mp;
    public new float attack => playerStats?.baseAttack ?? base.attack;
    public new float defence => playerStats?.baseDefense ?? base.defence;

    public int Gender
    {
        get => this.equip.gender;
        set
        {
            this.equip.gender = value;
            this.equipSkin.gender = value;
            this.RefEquip();
        }
    }

    public float MotionTime
    {
        get => motionTime;
        set => motionTime = value;
    }

    public TextMeshPro NameText
    {
        get => nameText;
        set => nameText = value;
    }

    public string Name
    {
        set => nameText.text = value;
    }

    public bool FixedTarget
    {
        get => fixedTarget;
        set => fixedTarget = value;
    }

    protected override void Awake()
    {
        base.Awake();
        InitializeComponents();
        SetupEventListeners();
    }

    void Start()
    {
        base.Start();

        if (this.player) // 플레이어인 경우
        {
            InitializePlayerSpecificSettings();
        }
    }

    void Update()
    {
        if (!Global.pause)
        {
            HandlePlayerUpdate();
        }
    }

    /// <summary>
    /// 플레이어 컴포넌트 초기화
    /// </summary>
    private void InitializeComponents()
    {
        playerStats = GetComponent<PlayerStats>();
        playerCombat = GetComponent<PlayerCombat>();
        playerController = GetComponent<PlayerController>();
        playerEquipment = GetComponent<PlayerEquipment>();
        playerAnimation = GetComponent<PlayerAnimation>();

        // 컴포넌트 존재 확인
        ValidateComponents();
    }

    /// <summary>
    /// 컴포넌트 유효성 검사
    /// </summary>
    private void ValidateComponents()
    {
        if (playerStats == null) Debug.LogWarning("PlayerStats component missing");
        if (playerCombat == null) Debug.LogWarning("PlayerCombat component missing");
        if (playerController == null) Debug.LogWarning("PlayerController component missing");
        if (playerEquipment == null) Debug.LogWarning("PlayerEquipment component missing");
        if (playerAnimation == null) Debug.LogWarning("PlayerAnimation component missing");
    }

    /// <summary>
    /// 이벤트 리스너 설정
    /// </summary>
    private void SetupEventListeners()
    {
        if (playerStats != null)
        {
            playerStats.OnHealthChanged += OnHealthChanged;
            playerStats.OnManaChanged += OnManaChanged;
        }

        if (playerCombat != null)
        {
            playerCombat.OnDamageDealt += OnDamageDealt;
            playerCombat.OnDamageTaken += OnDamageTaken;
            playerCombat.OnCombatStart += OnCombatStart;
            playerCombat.OnCombatEnd += OnCombatEnd;
        }

        if (playerController != null)
        {
            playerController.OnMove += OnMove;
            playerController.OnJump += OnJump;
            playerController.OnAttack += OnAttack;
            playerController.OnDirectionChanged += OnDirectionChanged;
        }

        if (playerEquipment != null)
        {
            playerEquipment.OnItemEquipped += OnItemEquipped;
            playerEquipment.OnItemUnequipped += OnItemUnequipped;
        }
    }

    /// <summary>
    /// 플레이어 전용 설정 초기화
    /// </summary>
    private void InitializePlayerSpecificSettings()
    {
        MainCamera cam = Camera.main.GetComponent<MainCamera>();
        cam.SetTarget(this.gameObject);

        if (PlayerPrefs.GetInt("AttackButton", 0) == 1)
        {
            this.attack = true;
        }
    }

    /// <summary>
    /// 플레이어 업데이트 로직
    /// </summary>
    private void HandlePlayerUpdate()
    {
        var now = Time.time * MILLISECONDS_PER_SECOND;

        // NPC 이동 처리 (플레이어가 아닌 경우)
        if (!this.player)
        {
            HandleNPCMovement();
        }

        base.Update();

        // 사망 처리
        HandleDeathState();

        // 타겟 처리 (기존 로직 유지)
        HandleTargeting(now);

        // 맵 경계 처리
        HandleMapBoundaries();

        // PvP 플레이어 스킬 사용
        HandlePvPSkills(now);
    }

    /// <summary>
    /// NPC 이동 처리
    /// </summary>
    private void HandleNPCMovement()
    {
        if (this.moveTarget != Vector2.zero)
        {
            Vector2 pos = this.transform.position;
            Vector2 dir = this.moveTarget - pos;
            float distance = dir.magnitude;

            if (distance > MOVE_THRESHOLD)
            {
                dir.Normalize();
                this.dx = dir.x;
                this.dy = dir.y;
            }
            else
            {
                this.moveTarget = Vector2.zero;
                this.SetStatus("move", false);
            }
        }
    }

    /// <summary>
    /// 사망 상태 처리
    /// </summary>
    private void HandleDeathState()
    {
        if (this.hp <= 0)
        {
            if (!death)
            {
                this.SetStatus("death", true);
                death = true;
                this.ClearCondition();
            }
        }
    }

    /// <summary>
    /// 타겟팅 처리
    /// </summary>
    private void HandleTargeting(float now)
    {
        if (this.target != null)
        {
            // Aim 표시 처리
            if (this.aim != null)
            {
                if (!this.aim.activeSelf) this.aim.SetActive(true);
                Vector3 aimPos = this.target.transform.position;
                aimPos.z = -199;
                this.aim.transform.position = aimPos;
                this.aim.transform.Translate(0, 32, -1);
            }

            // 사격 자세 처리
            if (this.attackType >= 3) // 총일 경우
            {
                if (!this.shotTarget) this.SetShotTarget(true);
                this.shotTarget = true;
                this.shotTargetTime = now;
            }
            else
            {
                if (this.shotTarget) this.SetShotTarget(false);
                this.shotTarget = false;
            }

            // 방향 설정
            if (this.target.GetComponent<Actor>().hp > 0)
            {
                Vector3 pdir = this.target.transform.position - transform.position;
                if (pdir.x > 0) this.dir = 1;
                else this.dir = -1;
            }
            else
            {
                this.target = null;
                this.fixedTarget = false;
            }

            if (this.targetDistance > LONG_DISTANCE_THRESHOLD)
                this.fixedTarget = false;
        }
        else
        {
            if (this.aim != null)
            {
                if (this.aim.activeSelf) this.aim.SetActive(false);
            }

            if (now - this.shotTargetTime > SHOT_TARGET_COOLDOWN)
            {
                if (this.shotTarget) this.SetShotTarget(false);
                this.shotTarget = false;
            }

            this.fixedTarget = false;
        }
    }

    /// <summary>
    /// 맵 경계 처리
    /// </summary>
    private void HandleMapBoundaries()
    {
        if (Global.controller.MapManager != null)
        {
            float x = 0f;
            Vector3 pos = this.transform.position;
            if (pos.x < Global.controller.MapManager.MapMinX) x = Global.controller.MapManager.MapMinX;
            else if (pos.x > Global.controller.MapManager.MapMaxX) x = Global.controller.MapManager.MapMaxX;

            if (x != 0f)
            {
                pos.x = x;
                if (physicsBody != null)
                    physicsBody.MovePosition(pos);
                else
                    this.transform.position = pos;
            }
        }
    }

    /// <summary>
    /// PvP 스킬 처리
    /// </summary>
    private void HandlePvPSkills(float now)
    {
        if (!this.player)
        {
            for (int i = 0; i < this.active.Count; i++)
            {
                if (this.active[i].remainCoolTime > 0)
                {
                    float rate = (now - this.active[i].usedTime) / this.active[i].remainCoolTime;
                    if (rate >= 1)
                    {
                        rate = 1f;
                        this.active[i].remainCoolTime = 0;
                        this.active[i].usedTime = 0;
                    }
                }
                else
                {
                    this.UseActive(i);
                }
            }
        }
    }

    // ========================================
    // 이벤트 핸들러들
    // ========================================

    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        // UI 업데이트 등 필요한 처리
    }

    private void OnManaChanged(float currentMana, float maxMana)
    {
        // UI 업데이트 등 필요한 처리
    }

    private void OnDamageDealt(Deal damage)
    {
        // 피해 입힌 후 처리
    }

    private void OnDamageTaken(float damage)
    {
        // 피해 받은 후 처리
    }

    private void OnCombatStart()
    {
        // 전투 시작 처리
    }

    private void OnCombatEnd()
    {
        // 전투 종료 처리
    }

    private void OnMove(Vector2 moveDirection)
    {
        // 이동 처리
    }

    private void OnJump()
    {
        // 점프 처리
    }

    private void OnAttack()
    {
        // 공격 처리
    }

    private void OnDirectionChanged(int direction)
    {
        this.dir = direction;
    }

    private void OnItemEquipped(EquipmentSlot slot, IEquipmentItem item)
    {
        // 장비 착용 후 처리
        RefreshStats();
    }

    private void OnItemUnequipped(EquipmentSlot slot, IEquipmentItem item)
    {
        // 장비 해제 후 처리
        RefreshStats();
    }

    // ========================================
    // 플레이어 메서드들
    // ========================================

    public override Stat ResultStat()
    {
        return playerStats?.GetFinalStats() ?? base.ResultStat();
    }

    public override ErrMsg UseActive(int activeNo)
    {
        if (playerCombat != null)
        {
            return playerCombat.UseActiveSkill(activeNo);
        }

        // 기존 로직 사용
        return base.UseActive(activeNo);
    }

    public void SetEquip(int value, bool unequip, bool sound = true)
    {
        if (playerEquipment != null)
        {
            if (unequip)
            {
                // 장비 해제 로직
            }
            else
            {
                // 장비 착용 로직
            }
        }
    }

    public void SetEquip(Equip equip)
    {
        this.equip = equip;
        RefreshEquipment();
    }

    public void SetEquipSkin(Equip equipSkin)
    {
        this.equipSkin = equipSkin;
        RefreshEquipment();
    }

    public void Jump()
    {
        if (playerController != null)
        {
            playerController.Jump();
        }
        else
        {
            // 기본 점프 로직
            if (this.collision.enabled)
            {
                this.SetStatus("jump", true);
                this.collision.enabled = false;
                Vector3 vec = this.transform.position;
                vec.z = -200f;
                this.transform.position = vec;
                image.transform.DOLocalMove(new Vector3(0f, 1.0f, 0f), 0.5f).SetEase(Ease.OutQuint).OnComplete(() => {
                    image.transform.DOLocalMove(new Vector3(0f, 0f, 0f), 0.5f).SetEase(Ease.OutBounce).OnComplete(() => {
                        Vector3 vec = this.transform.position;
                        vec.z = 0f;
                        this.transform.position = vec;
                        this.collision.enabled = true;
                    });
                });
            }
        }
    }

    public void Revival()
    {
        if (playerStats != null)
        {
            playerStats.FullRestore();
        }
        else
        {
            // 기본 체력 복구
            this.hp = Calc.ResultStat(this.rStat, "mhp");
        }

        this.death = false;
        this.SetStatus("death", false);
        this.SetStatus("ref", true);
    }

    public void CallMinion()
    {
        GameObject[] list = GameObject.FindGameObjectsWithTag("Minion");
        foreach (GameObject candidate in list)
        {
            candidate.transform.position = this.transform.position;
            candidate.GetComponent<Minion>().target = null;
        }
    }

    // ========================================
    // 플레이어 기능들
    // ========================================

    public override void damaged()
    {
        if (!this.obj) this.SetStatus("damaged", true);
    }

    public override void PlayBulletShell(bool forced)
    {
        if (this.attackType >= 3 || forced)
        {
            if (this.shellParticle != null) this.shellParticle.Play();
            if (this.attackEffect != null) this.attackEffect.Play();
        }
    }

    public void SetShotTarget(bool shotTarget)
    {
        this.upperBody.SetBool("shotTarget", shotTarget);
        this.lowerBody.SetBool("shotTarget", shotTarget);
        this.arm.SetBool("shotTarget", shotTarget);
        this.head.SetBool("shotTarget", shotTarget);
        foreach (Animator anim in this.equipAnim)
        {
            anim.SetBool("shotTarget", shotTarget);
        }
    }

    public override void SetDir(int d)
    {
        var bodyScale = this.upperBody.transform.localScale;
        bodyScale.x = Mathf.Abs(bodyScale.x) * d;
        this.upperBody.transform.localScale = bodyScale;
        this.lowerBody.transform.localScale = bodyScale;
        this.arm.transform.localScale = bodyScale;
        this.head.transform.localScale = bodyScale;
        foreach (Animator anim in this.equipAnim)
        {
            anim.transform.localScale = bodyScale;
        }

        this.light.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, -90f * d));
    }

    public override void RefEquip()
    {
        RefreshEquipment();
    }

    /// <summary>
    /// 장비 새로고침
    /// </summary>
    private void RefreshEquipment()
    {
        playerEquipment?.RefreshEquipment();

        // 성별별 바디 설정
        if (this.equip.gender == 0)
        {
            foreach (var b in this.maleBody) b.SetActive(true);
            foreach (var b in this.femaleBody) b.SetActive(false);
            this.upperBody = this.maleBody[0].GetComponent<Animator>();
            this.lowerBody = this.maleBody[1].GetComponent<Animator>();
            this.head = this.maleBody[2].GetComponent<Animator>();
            this.arm = this.maleBody[3].GetComponent<Animator>();
        }
        else if (this.equip.gender == 1)
        {
            foreach (var b in this.maleBody) b.SetActive(false);
            foreach (var b in this.femaleBody) b.SetActive(true);
            this.upperBody = this.femaleBody[0].GetComponent<Animator>();
            this.lowerBody = this.femaleBody[1].GetComponent<Animator>();
            this.head = this.femaleBody[2].GetComponent<Animator>();
            this.arm = this.femaleBody[3].GetComponent<Animator>();
        }

        this.SetStatus("ref", true);
        this.SetShotTarget(this.shotTarget);
    }

    /// <summary>
    /// 스탯 새로고침
    /// </summary>
    private void RefreshStats()
    {
        playerStats?.GetFinalStats();
    }

    public void SetAttack(int attackType)
    {
        this.upperBody.SetInteger("attack", attackType);
        this.lowerBody.SetInteger("attack", attackType);
        this.arm.SetInteger("attack", attackType);
        this.head.SetInteger("attack", attackType);

        this.SetEquipAnimation("attack", attackType);
    }

    // 애니메이션 상태 설정
    public override void SetStatus(string status, bool value)
    {
        if (playerAnimation != null)
        {
            playerAnimation.SetAnimationState(status, value);
        }
        else
        {
            // 기본 애니메이션 시스템 사용
            SetDirectAnimationState(status, value);
        }
    }

    public override void SetStatus(string status, float fValue)
    {
        if (playerAnimation != null)
        {
            playerAnimation.SetAnimationState(status, fValue);
        }
        else
        {
            SetDirectAnimationState(status, fValue);
        }
    }

    public override void SetStatus(string status, int iValue)
    {
        if (playerAnimation != null)
        {
            playerAnimation.SetAnimationState(status, iValue);
        }
        else
        {
            SetDirectAnimationState(status, iValue);
        }
    }

    // 기본 애니메이션 시스템
    private void SetDirectAnimationState(string status, bool value)
    {
        if (status == "move")
        {
            this.upperBody.SetBool(status, value);
            this.lowerBody.SetBool(status, value);
            this.arm.SetBool(status, value);
            this.head.SetBool(status, value);
            this.SetEquipAnimation(status, value);
            this.move = value;
        }
        else if (status == "death")
        {
            this.upperBody.SetBool(status, value);
            this.lowerBody.SetBool(status, value);
            this.arm.SetBool(status, value);
            this.head.SetBool(status, value);
            this.SetEquipAnimation(status, value);
        }
        // 다른 상태들 추가 가능
    }

    private void SetDirectAnimationState(string status, float fValue)
    {
        if (status == "attackSpeed")
        {
            this.upperBody.SetFloat(status, fValue);
            this.lowerBody.SetFloat(status, fValue);
            this.arm.SetFloat(status, fValue);
            this.head.SetFloat(status, fValue);
            this.SetEquipAnimation(status, fValue);
        }
    }

    private void SetDirectAnimationState(string status, int iValue)
    {
        if (status == "motionStart")
        {
            if (iValue == 100)
            {
                this.upperBody.SetTrigger("reload");
                this.lowerBody.SetTrigger("reload");
                this.arm.SetTrigger("reload");
                this.head.SetTrigger("reload");
                this.SetEquipAnimation("reload");
            }
            else
            {
                this.upperBody.SetInteger("motionStart", iValue);
                this.lowerBody.SetInteger("motionStart", iValue);
                this.arm.SetInteger("motionStart", iValue);
                this.head.SetInteger("motionStart", iValue);
                this.SetEquipAnimation("motionStart", iValue);
                this.motionStartTime = Time.time * MILLISECONDS_PER_SECOND + this.GetAnimTime();
            }
        }
        // 다른 정수 상태들 추가 가능
    }

    // 장비 애니메이션 메서드들
    public void SetEquipAnimation(string status, float value)
    {
        SetEquipAnimation(status, "float", false, value);
    }

    public void SetEquipAnimation(string status, bool value)
    {
        SetEquipAnimation(status, "bool", value, 0f);
    }

    public void SetEquipAnimation(string status)
    {
        SetEquipAnimation(status, "trigger", false, 0f);
    }

    public void SetEquipAnimation(string status, int value)
    {
        SetEquipAnimation(status, "int", false, 0f, value);
    }

    public void SetEquipAnimation(string status, string type, bool bValue, float fValue, int iValue = 0)
    {
        if (status == "attack")
        {
            float multiplier = 1.0f;
            float coolTime = this.attackCooltime / (1 + this.rStat.attSpeedInc);

            if (this.animSpeed > coolTime)
                multiplier = this.animSpeed / (coolTime);

            SetStatus("attackSpeed", multiplier);
        }

        foreach (Animator anim in this.equipAnim)
        {
            switch (type)
            {
                case "trigger":
                    anim.SetTrigger(status);
                    break;
                case "bool":
                    anim.SetBool(status, bValue);
                    break;
                case "float":
                    anim.SetFloat(status, fValue);
                    break;
                case "int":
                    anim.SetInteger(status, iValue);
                    break;
            }
        }
    }

    private float GetAnimTime()
    {
        float coolTime = this.attackCooltime / (1 + this.rStat.attSpeedInc);
        if (this.animSpeed > coolTime)
            return coolTime;
        else
            return this.animSpeed;
    }

    public override Deal MakeDeal()
    {
        return playerCombat?.CreateDamageDealer() ?? base.MakeDeal();
    }

    public override Deal MakeDeal(bool isSkill)
    {
        return playerCombat?.CreateDamageDealer() ?? base.MakeDeal(isSkill);
    }

    private void OnDestroy()
    {
        // 이벤트 리스너 정리
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= OnHealthChanged;
            playerStats.OnManaChanged -= OnManaChanged;
        }

        if (playerCombat != null)
        {
            playerCombat.OnDamageDealt -= OnDamageDealt;
            playerCombat.OnDamageTaken -= OnDamageTaken;
            playerCombat.OnCombatStart -= OnCombatStart;
            playerCombat.OnCombatEnd -= OnCombatEnd;
        }

        if (playerController != null)
        {
            playerController.OnMove -= OnMove;
            playerController.OnJump -= OnJump;
            playerController.OnAttack -= OnAttack;
            playerController.OnDirectionChanged -= OnDirectionChanged;
        }

        if (playerEquipment != null)
        {
            playerEquipment.OnItemEquipped -= OnItemEquipped;
            playerEquipment.OnItemUnequipped -= OnItemUnequipped;
        }
    }
}