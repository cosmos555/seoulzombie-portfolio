using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// 플레이어 애니메이션 시스템
/// 캐릭터의 모든 애니메이션 상태와 전환을 관리합니다.
/// </summary>
public class PlayerAnimation : MonoBehaviour, IPlayerAnimation
{
    [Header("애니메이터 참조")]
    public Animator upperBodyAnimator;
    public Animator lowerBodyAnimator;
    public Animator armAnimator;
    public Animator headAnimator;

    [Header("장비 애니메이터")]
    public Animator[] equipAnimators;

    [Header("애니메이션 설정")]
    public float animationSpeed = 600f;
    public RuntimeAnimatorController maleBodyController;
    public RuntimeAnimatorController femaleBodyController;

    // 현재 애니메이션 상태
    private string currentState = "idle";
    private int currentDirection = 1;
    private bool isMoving = false;
    private bool isAttacking = false;

    // 컴포넌트 참조
    private Player player;
    private PlayerController playerController;
    private PlayerEquipment playerEquipment;

    // 이벤트
    public event Action<string> OnAnimationStateChanged;
    public event Action<int> OnDirectionChanged;

    private void Awake()
    {
        InitializeComponents();
        SetupEventListeners();
    }

    /// <summary>
    /// 컴포넌트 초기화
    /// </summary>
    private void InitializeComponents()
    {
        player = GetComponent<Player>();
        playerController = GetComponent<PlayerController>();
        playerEquipment = GetComponent<PlayerEquipment>();

        // 애니메이터가 없으면 자동으로 찾기
        if (upperBodyAnimator == null)
            upperBodyAnimator = GetComponentInChildren<Animator>();
    }

    /// <summary>
    /// 이벤트 리스너 설정
    /// </summary>
    private void SetupEventListeners()
    {
        if (playerController != null)
        {
            playerController.OnMove += HandleMovement;
            playerController.OnAttack += HandleAttack;
            playerController.OnJump += HandleJump;
            playerController.OnDirectionChanged += HandleDirectionChange;
        }

        if (playerEquipment != null)
        {
            playerEquipment.OnItemEquipped += HandleEquipmentChange;
            playerEquipment.OnSkinEquipped += HandleSkinChange;
        }
    }

    /// <summary>
    /// 이동 애니메이션 처리
    /// </summary>
    private void HandleMovement(Vector2 moveInput)
    {
        bool wasMoving = isMoving;
        isMoving = Mathf.Abs(moveInput.x) > 0.1f;

        if (isMoving != wasMoving)
        {
            string newState = isMoving ? "walk" : "idle";
            ChangeAnimationState(newState);
        }
    }

    /// <summary>
    /// 공격 애니메이션 처리
    /// </summary>
    private void HandleAttack()
    {
        ChangeAnimationState("attack");
        isAttacking = true;

        // 공격 애니메이션 완료 후 idle로 복귀
        Invoke(nameof(EndAttackAnimation), 0.5f);
    }

    /// <summary>
    /// 점프 애니메이션 처리
    /// </summary>
    private void HandleJump()
    {
        ChangeAnimationState("jump");
    }

    /// <summary>
    /// 방향 변경 처리
    /// </summary>
    private void HandleDirectionChange(int direction)
    {
        if (currentDirection != direction)
        {
            currentDirection = direction;
            ApplyDirection(direction);
            OnDirectionChanged?.Invoke(direction);
        }
    }

    /// <summary>
    /// 장비 변경 시 애니메이션 업데이트
    /// </summary>
    private void HandleEquipmentChange(EquipmentSlot slot, IEquipmentItem item)
    {
        RefreshEquipmentAnimations();
    }

    /// <summary>
    /// 스킨 변경 시 애니메이션 업데이트
    /// </summary>
    private void HandleSkinChange(EquipmentSlot slot, IEquipmentItem skin)
    {
        RefreshSkinAnimations();
    }

    /// <summary>
    /// 애니메이션 상태 변경
    /// </summary>
    public void ChangeAnimationState(string newState)
    {
        if (currentState == newState) return;

        string previousState = currentState;
        currentState = newState;

        // 모든 애니메이터에 상태 적용
        SetAnimatorState(upperBodyAnimator, newState);
        SetAnimatorState(lowerBodyAnimator, newState);
        SetAnimatorState(armAnimator, newState);
        SetAnimatorState(headAnimator, newState);

        // 장비 애니메이터에도 적용
        if (equipAnimators != null)
        {
            foreach (var animator in equipAnimators)
            {
                SetAnimatorState(animator, newState);
            }
        }

        OnAnimationStateChanged?.Invoke(newState);
    }

    /// <summary>
    /// 개별 애니메이터 상태 설정
    /// </summary>
    private void SetAnimatorState(Animator animator, string state)
    {
        if (animator == null) return;

        // 애니메이션 속도 설정
        animator.speed = animationSpeed / 600f;

        // 상태별 애니메이션 트리거
        switch (state.ToLower())
        {
            case "idle":
                animator.SetBool("isMoving", false);
                animator.SetBool("isAttacking", false);
                break;
            case "walk":
            case "run":
                animator.SetBool("isMoving", true);
                break;
            case "attack":
                animator.SetTrigger("attack");
                animator.SetBool("isAttacking", true);
                break;
            case "jump":
                animator.SetTrigger("jump");
                break;
            case "damaged":
                animator.SetTrigger("damaged");
                break;
            case "die":
                animator.SetTrigger("die");
                break;
        }
    }

    /// <summary>
    /// 방향 적용
    /// </summary>
    private void ApplyDirection(int direction)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    /// <summary>
    /// 성별에 따른 애니메이터 설정
    /// </summary>
    public void SetGenderAnimations(int gender)
    {
        RuntimeAnimatorController controller = gender == 0 ? maleBodyController : femaleBodyController;

        if (upperBodyAnimator != null && controller != null)
        {
            upperBodyAnimator.runtimeAnimatorController = controller;
        }

        if (lowerBodyAnimator != null && controller != null)
        {
            lowerBodyAnimator.runtimeAnimatorController = controller;
        }
    }

    /// <summary>
    /// 장비 애니메이션 새로고침
    /// </summary>
    public void RefreshEquipmentAnimations()
    {
        if (playerEquipment == null) return;

        // 모든 장비 슬롯 확인하여 애니메이션 업데이트
        foreach (EquipmentSlot slot in System.Enum.GetValues(typeof(EquipmentSlot)))
        {
            var equippedItem = playerEquipment.GetEquippedItem(slot);
            if (equippedItem != null)
            {
                // 장비별 애니메이션 컨트롤러 적용
                ApplyEquipmentAnimation(slot, equippedItem);
            }
        }
    }

    /// <summary>
    /// 스킨 애니메이션 새로고침
    /// </summary>
    public void RefreshSkinAnimations()
    {
        // 스킨 애니메이션 업데이트 로직
        RefreshEquipmentAnimations();
    }

    /// <summary>
    /// 특정 장비의 애니메이션 적용
    /// </summary>
    private void ApplyEquipmentAnimation(EquipmentSlot slot, IEquipmentItem item)
    {
        // 장비 종류에 따른 애니메이션 컨트롤러 변경
        // 장비 데이터에서 애니메이션 컨트롤러 정보 가져오기 예정
    }

    /// <summary>
    /// 공격 애니메이션 종료
    /// </summary>
    private void EndAttackAnimation()
    {
        isAttacking = false;

        if (isMoving)
        {
            ChangeAnimationState("walk");
        }
        else
        {
            ChangeAnimationState("idle");
        }
    }

    /// <summary>
    /// 애니메이션 속도 설정
    /// </summary>
    public void SetAnimationSpeed(float speed)
    {
        animationSpeed = Mathf.Max(0.1f, speed);

        // 모든 애니메이터에 속도 적용
        SetAnimatorSpeed(upperBodyAnimator, animationSpeed);
        SetAnimatorSpeed(lowerBodyAnimator, animationSpeed);
        SetAnimatorSpeed(armAnimator, animationSpeed);
        SetAnimatorSpeed(headAnimator, animationSpeed);

        if (equipAnimators != null)
        {
            foreach (var animator in equipAnimators)
            {
                SetAnimatorSpeed(animator, animationSpeed);
            }
        }
    }

    /// <summary>
    /// 개별 애니메이터 속도 설정
    /// </summary>
    private void SetAnimatorSpeed(Animator animator, float speed)
    {
        if (animator != null)
        {
            animator.speed = speed / 600f;
        }
    }

    /// <summary>
    /// 애니메이션 상태 설정 (bool 값)
    /// </summary>
    public void SetAnimationState(string parameter, bool value)
    {
        SetAnimatorParameter(upperBodyAnimator, parameter, value);
        SetAnimatorParameter(lowerBodyAnimator, parameter, value);
        SetAnimatorParameter(armAnimator, parameter, value);
        SetAnimatorParameter(headAnimator, parameter, value);

        if (equipAnimators != null)
        {
            foreach (var animator in equipAnimators)
            {
                SetAnimatorParameter(animator, parameter, value);
            }
        }
    }

    /// <summary>
    /// 애니메이션 상태 설정 (float 값)
    /// </summary>
    public void SetAnimationState(string parameter, float value)
    {
        SetAnimatorParameter(upperBodyAnimator, parameter, value);
        SetAnimatorParameter(lowerBodyAnimator, parameter, value);
        SetAnimatorParameter(armAnimator, parameter, value);
        SetAnimatorParameter(headAnimator, parameter, value);

        if (equipAnimators != null)
        {
            foreach (var animator in equipAnimators)
            {
                SetAnimatorParameter(animator, parameter, value);
            }
        }
    }

    /// <summary>
    /// 애니메이션 상태 설정 (int 값)
    /// </summary>
    public void SetAnimationState(string parameter, int value)
    {
        SetAnimatorParameter(upperBodyAnimator, parameter, value);
        SetAnimatorParameter(lowerBodyAnimator, parameter, value);
        SetAnimatorParameter(armAnimator, parameter, value);
        SetAnimatorParameter(headAnimator, parameter, value);

        if (equipAnimators != null)
        {
            foreach (var animator in equipAnimators)
            {
                SetAnimatorParameter(animator, parameter, value);
            }
        }
    }

    /// <summary>
    /// 개별 애니메이터 파라미터 설정
    /// </summary>
    private void SetAnimatorParameter(Animator animator, string parameter, bool value)
    {
        if (animator != null && animator.parameters != null)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == parameter && param.type == AnimatorControllerParameterType.Bool)
                {
                    animator.SetBool(parameter, value);
                    break;
                }
            }
        }
    }

    private void SetAnimatorParameter(Animator animator, string parameter, float value)
    {
        if (animator != null && animator.parameters != null)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == parameter && param.type == AnimatorControllerParameterType.Float)
                {
                    animator.SetFloat(parameter, value);
                    break;
                }
            }
        }
    }

    private void SetAnimatorParameter(Animator animator, string parameter, int value)
    {
        if (animator != null && animator.parameters != null)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == parameter && param.type == AnimatorControllerParameterType.Int)
                {
                    animator.SetInteger(parameter, value);
                    break;
                }
            }
        }
    }

    private void OnDestroy()
    {
        // 이벤트 리스너 정리
        if (playerController != null)
        {
            playerController.OnMove -= HandleMovement;
            playerController.OnAttack -= HandleAttack;
            playerController.OnJump -= HandleJump;
            playerController.OnDirectionChanged -= HandleDirectionChange;
        }

        if (playerEquipment != null)
        {
            playerEquipment.OnItemEquipped -= HandleEquipmentChange;
            playerEquipment.OnSkinEquipped -= HandleSkinChange;
        }
    }
}