/// <summary>
/// 팩토리 패턴 기본 인터페이스
/// 객체 생성을 캡슐화합니다.
/// </summary>
public interface IFactory<T>
{
    /// <summary>
    /// 객체 생성
    /// </summary>
    T Create();
}

/// <summary>
/// 매개변수가 있는 팩토리 인터페이스
/// </summary>
public interface IFactory<T, TParam>
{
    /// <summary>
    /// 매개변수를 받아 객체 생성
    /// </summary>
    T Create(TParam parameter);
}

/// <summary>
/// 복수 매개변수 팩토리 인터페이스
/// </summary>
public interface IFactory<T, TParam1, TParam2>
{
    /// <summary>
    /// 복수 매개변수를 받아 객체 생성
    /// </summary>
    T Create(TParam1 param1, TParam2 param2);
}