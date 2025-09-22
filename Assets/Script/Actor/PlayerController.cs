using UnityEngine;
using System;

/// <summary>
/// 플레이어 입력 및 제어 시스템
/// 이동, 점프, 공격 등의 플레이어 조작을 담당합니다.
/// </summary>
public class PlayerController : MonoBehaviour, IPlayerController
{
    [Header("이동 설정")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("공격 설정")]
    public float attackCooldown = 1f;
    public int maxAttackCount = 3;

    // 컴포넌트 참조
    private Player player;
    private PlayerStats playerStats;
    private PlayerEquipment playerEquipment;
    private Rigidbody2D playerRigidbody;

    // 입력 상태
    private Vector2 moveInput;
    private bool jumpInput;
    private bool attackInput;
    private bool isGrounded;

    // 공격 상태
    private float lastAttackTime;
    private int currentAttackCount;

    // 이벤트
    public event Action<Vector2> OnMove;
    public event Action OnJump;
    public event Action OnAttack;
    public event Action<int> OnDirectionChanged;

    private void Awake()
    {
        InitializeComponents();
    }

    private void Update()
    {
        HandleInput();
        ProcessMovement();
        ProcessAttack();
    }

    /// <summary>
    /// 컴포넌트 초기화
    /// </summary>
    private void InitializeComponents()
    {
        player = GetComponent<Player>();
        playerStats = GetComponent<PlayerStats>();
        playerEquipment = GetComponent<PlayerEquipment>();
        playerRigidbody = GetComponent<Rigidbody2D>();

        if (playerRigidbody == null)
        {
            playerRigidbody = gameObject.AddComponent<Rigidbody2D>();
        }
    }

    /// <summary>
    /// 입력 처리
    /// </summary>
    private void HandleInput()
    {
        // 이동 입력
        moveInput.x = Input.GetAxisRaw("Horizontal");

        // 점프 입력
        jumpInput = Input.GetButtonDown("Jump");

        // 공격 입력
        attackInput = Input.GetButtonDown("Fire1");
    }

    /// <summary>
    /// 이동 처리
    /// </summary>
    private void ProcessMovement()
    {
        // 수평 이동
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            Vector2 velocity = playerRigidbody.velocity;
            velocity.x = moveInput.x * moveSpeed;
            playerRigidbody.velocity = velocity;

            // 방향 변경 이벤트
            int direction = moveInput.x > 0 ? 1 : -1;
            OnDirectionChanged?.Invoke(direction);
            OnMove?.Invoke(moveInput);
        }

        // 점프 처리
        if (jumpInput && isGrounded && playerStats.IsAlive())
        {
            Jump();
        }
    }

    /// <summary>
    /// 점프 실행
    /// </summary>
    public void Jump()
    {
        if (!isGrounded || !playerStats.IsAlive()) return;

        playerRigidbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
        OnJump?.Invoke();
    }

    /// <summary>
    /// 공격 처리
    /// </summary>
    private void ProcessAttack()
    {
        if (attackInput && CanAttack())
        {
            PerformAttack();
        }

        // 공격 쿨다운 관리
        if (Time.time - lastAttackTime > attackCooldown)
        {
            currentAttackCount = 0;
        }
    }

    /// <summary>
    /// 공격 가능 여부 확인
    /// </summary>
    private bool CanAttack()
    {
        return playerStats.IsAlive() &&
               currentAttackCount < maxAttackCount &&
               Time.time - lastAttackTime > (attackCooldown / maxAttackCount);
    }

    /// <summary>
    /// 공격 실행
    /// </summary>
    public void PerformAttack()
    {
        if (!CanAttack()) return;

        lastAttackTime = Time.time;
        currentAttackCount++;

        OnAttack?.Invoke();
    }

    /// <summary>
    /// 특정 방향으로 이동
    /// </summary>
    public void MoveToDirection(Vector2 direction)
    {
        moveInput = direction.normalized;
    }

    /// <summary>
    /// 이동 정지
    /// </summary>
    public void StopMovement()
    {
        moveInput = Vector2.zero;
        if (playerRigidbody != null)
        {
            Vector2 velocity = playerRigidbody.velocity;
            velocity.x = 0f;
            playerRigidbody.velocity = velocity;
        }
    }

    /// <summary>
    /// 플레이어 위치 설정
    /// </summary>
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }

    /// <summary>
    /// 지면 충돌 감지
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    /// <summary>
    /// 플레이어 활성화/비활성화
    /// </summary>
    public void SetControlEnabled(bool enabled)
    {
        this.enabled = enabled;
        if (!enabled)
        {
            StopMovement();
        }
    }
}