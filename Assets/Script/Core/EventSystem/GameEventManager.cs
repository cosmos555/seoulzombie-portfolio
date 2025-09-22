using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 게임 이벤트 관리자
/// Observer 패턴을 구현하여 게임 전역 이벤트를 관리합니다.
/// </summary>
public class GameEventManager : MonoBehaviour
{
    private static GameEventManager _instance;
    public static GameEventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameEventManager>();
                if (_instance == null)
                {
                    GameObject eventManager = new GameObject("GameEventManager");
                    _instance = eventManager.AddComponent<GameEventManager>();
                    DontDestroyOnLoad(eventManager);
                }
            }
            return _instance;
        }
    }

    // 이벤트 딕셔너리
    private Dictionary<Type, List<IGameEventListener>> eventListeners = new Dictionary<Type, List<IGameEventListener>>();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 이벤트 리스너 등록
    /// </summary>
    public void RegisterListener<T>(IGameEventListener<T> listener) where T : IGameEvent
    {
        Type eventType = typeof(T);

        if (!eventListeners.ContainsKey(eventType))
        {
            eventListeners[eventType] = new List<IGameEventListener>();
        }

        if (!eventListeners[eventType].Contains(listener))
        {
            eventListeners[eventType].Add(listener);
        }
    }

    /// <summary>
    /// 이벤트 리스너 해제
    /// </summary>
    public void UnregisterListener<T>(IGameEventListener<T> listener) where T : IGameEvent
    {
        Type eventType = typeof(T);

        if (eventListeners.ContainsKey(eventType))
        {
            eventListeners[eventType].Remove(listener);

            if (eventListeners[eventType].Count == 0)
            {
                eventListeners.Remove(eventType);
            }
        }
    }

    /// <summary>
    /// 이벤트 발생
    /// </summary>
    public void TriggerEvent<T>(T gameEvent) where T : IGameEvent
    {
        Type eventType = typeof(T);

        if (eventListeners.ContainsKey(eventType))
        {
            // 리스트 복사로 안전한 이터레이션
            var listeners = new List<IGameEventListener>(eventListeners[eventType]);

            foreach (var listener in listeners)
            {
                if (listener is IGameEventListener<T> typedListener)
                {
                    try
                    {
                        typedListener.OnEventReceived(gameEvent);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"이벤트 처리 중 오류 발생: {e.Message}");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 모든 리스너 정리
    /// </summary>
    public void ClearAllListeners()
    {
        eventListeners.Clear();
    }

    /// <summary>
    /// 특정 타입의 리스너 정리
    /// </summary>
    public void ClearListeners<T>() where T : IGameEvent
    {
        Type eventType = typeof(T);
        if (eventListeners.ContainsKey(eventType))
        {
            eventListeners.Remove(eventType);
        }
    }

    private void OnDestroy()
    {
        ClearAllListeners();
    }
}

/// <summary>
/// 게임 이벤트 인터페이스
/// </summary>
public interface IGameEvent
{
    DateTime TimeStamp { get; }
}

/// <summary>
/// 게임 이벤트 리스너 인터페이스
/// </summary>
public interface IGameEventListener
{
}

/// <summary>
/// 타입 안전한 게임 이벤트 리스너 인터페이스
/// </summary>
public interface IGameEventListener<T> : IGameEventListener where T : IGameEvent
{
    void OnEventReceived(T gameEvent);
}