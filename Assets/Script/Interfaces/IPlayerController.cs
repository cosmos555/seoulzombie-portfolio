using UnityEngine;
using System;

/// <summary>
/// 플레이어 제어 인터페이스
/// 입력 처리, 이동, 공격 등의 플레이어 조작을 정의합니다.
/// </summary>
public interface IPlayerController
{
    // 이벤트
    event Action<Vector2> OnMove;
    event Action OnJump;
    event Action OnAttack;
    event Action<int> OnDirectionChanged;

    // 이동 제어
    void MoveToDirection(Vector2 direction);
    void StopMovement();
    void SetPosition(Vector3 position);

    // 액션 실행
    void Jump();
    void PerformAttack();

    // 제어 설정
    void SetControlEnabled(bool enabled);
}