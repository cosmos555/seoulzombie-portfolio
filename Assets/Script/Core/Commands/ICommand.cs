/// <summary>
/// 명령 패턴 인터페이스
/// 플레이어 액션을 캡슐화하여 실행, 취소, 재실행이 가능합니다.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// 명령 실행
    /// </summary>
    void Execute();

    /// <summary>
    /// 명령 취소 (실행 취소 가능한 경우)
    /// </summary>
    void Undo();

    /// <summary>
    /// 명령이 실행 취소 가능한지 여부
    /// </summary>
    bool CanUndo { get; }

    /// <summary>
    /// 명령 설명 (디버깅/로깅용)
    /// </summary>
    string Description { get; }
}