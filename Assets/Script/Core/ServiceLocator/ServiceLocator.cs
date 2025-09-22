using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 서비스 로케이터 패턴 구현
/// Global static 의존성을 대체하여 더 유연한 의존성 관리를 제공합니다.
/// </summary>
public class ServiceLocator : MonoBehaviour
{
    private static ServiceLocator _instance;
    public static ServiceLocator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ServiceLocator>();
                if (_instance == null)
                {
                    GameObject serviceLocator = new GameObject("ServiceLocator");
                    _instance = serviceLocator.AddComponent<ServiceLocator>();
                    DontDestroyOnLoad(serviceLocator);
                }
            }
            return _instance;
        }
    }

    // 서비스 딕셔너리
    private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDefaultServices();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 서비스 등록
    /// </summary>
    public void RegisterService<T>(T service) where T : class
    {
        Type serviceType = typeof(T);

        if (services.ContainsKey(serviceType))
        {
            Debug.LogWarning($"서비스 {serviceType.Name}이 이미 등록되어 있습니다. 기존 서비스를 덮어씁니다.");
        }

        services[serviceType] = service;
        Debug.Log($"서비스 등록: {serviceType.Name}");
    }

    /// <summary>
    /// 인터페이스로 서비스 등록
    /// </summary>
    public void RegisterService<TInterface, TImplementation>(TImplementation service)
        where TInterface : class
        where TImplementation : class, TInterface
    {
        Type interfaceType = typeof(TInterface);

        if (services.ContainsKey(interfaceType))
        {
            Debug.LogWarning($"서비스 {interfaceType.Name}이 이미 등록되어 있습니다. 기존 서비스를 덮어씁니다.");
        }

        services[interfaceType] = service;
        Debug.Log($"서비스 등록: {interfaceType.Name} -> {typeof(TImplementation).Name}");
    }

    /// <summary>
    /// 서비스 가져오기
    /// </summary>
    public T GetService<T>() where T : class
    {
        Type serviceType = typeof(T);

        if (services.TryGetValue(serviceType, out object service))
        {
            return service as T;
        }

        Debug.LogError($"서비스 {serviceType.Name}을 찾을 수 없습니다.");
        return null;
    }

    /// <summary>
    /// 서비스 존재 여부 확인
    /// </summary>
    public bool HasService<T>() where T : class
    {
        return services.ContainsKey(typeof(T));
    }

    /// <summary>
    /// 서비스 해제
    /// </summary>
    public void UnregisterService<T>() where T : class
    {
        Type serviceType = typeof(T);

        if (services.Remove(serviceType))
        {
            Debug.Log($"서비스 해제: {serviceType.Name}");
        }
        else
        {
            Debug.LogWarning($"해제할 서비스 {serviceType.Name}을 찾을 수 없습니다.");
        }
    }

    /// <summary>
    /// 모든 서비스 해제
    /// </summary>
    public void UnregisterAllServices()
    {
        services.Clear();
        Debug.Log("모든 서비스가 해제되었습니다.");
    }

    /// <summary>
    /// 기본 서비스들 초기화
    /// Global 클래스의 기능을 서비스로 분리
    /// </summary>
    private void InitializeDefaultServices()
    {
        // 게임 이벤트 매니저 등록
        var eventManager = GameEventManager.Instance;
        RegisterService<GameEventManager>(eventManager);

        // 명령 매니저 등록
        var commandManager = CommandManager.Instance;
        RegisterService<CommandManager>(commandManager);

        // 기존 Global 객체들을 서비스로 등록 (점진적 전환)
        RegisterGlobalServices();
    }

    /// <summary>
    /// 기존 Global 객체들을 서비스로 등록
    /// 점진적 전환을 위한 임시 메서드
    /// </summary>
    private void RegisterGlobalServices()
    {
        // Data 서비스 등록
        if (Global.data != null)
        {
            RegisterService<Data>(Global.data);
        }

        // Player 서비스 등록
        if (Global.player != null)
        {
            RegisterService<Player>(Global.player);
        }

        // Controller 서비스 등록
        if (Global.controller != null)
        {
            RegisterService<Controller>(Global.controller);
        }

        // SoundManager 서비스 등록
        if (Global.soundManager != null)
        {
            RegisterService<SoundManager>(Global.soundManager);
        }

        // PoolManager 서비스 등록
        if (Global.poolManager != null)
        {
            RegisterService<PoolManager>(Global.poolManager);
        }

        // MainCamera 서비스 등록
        if (Global.mainCamera != null)
        {
            RegisterService<MainCamera>(Global.mainCamera);
        }

        // Chat 서비스 등록
        if (Global.chat != null)
        {
            RegisterService<Chat>(Global.chat);
        }

        // Online 서비스 등록
        if (Global.online != null)
        {
            RegisterService<Online>(Global.online);
        }

        // GoogleAds 서비스 등록
        if (Global.googleAds != null)
        {
            RegisterService<GoogleAds>(Global.googleAds);
        }

        // Connection 서비스 등록
        if (Global.connection != null)
        {
            RegisterService<Connection>(Global.connection);
        }
    }

    /// <summary>
    /// 서비스 목록 출력 (디버깅용)
    /// </summary>
    public void LogRegisteredServices()
    {
        Debug.Log("=== 등록된 서비스 목록 ===");
        foreach (var service in services)
        {
            Debug.Log($"- {service.Key.Name}: {service.Value.GetType().Name}");
        }
        Debug.Log("========================");
    }

    private void OnDestroy()
    {
        UnregisterAllServices();
    }
}

/// <summary>
/// ServiceLocator에 대한 확장 메서드들
/// 더 편리한 사용을 위한 헬퍼 메서드들
/// </summary>
public static class ServiceLocatorExtensions
{
    /// <summary>
    /// 빠른 서비스 접근
    /// </summary>
    public static T Get<T>() where T : class
    {
        return ServiceLocator.Instance.GetService<T>();
    }

    /// <summary>
    /// 안전한 서비스 접근 (null 체크 포함)
    /// </summary>
    public static T TryGet<T>() where T : class
    {
        return ServiceLocator.Instance.HasService<T>() ? ServiceLocator.Instance.GetService<T>() : null;
    }

    /// <summary>
    /// 서비스 등록 헬퍼
    /// </summary>
    public static void Register<T>(T service) where T : class
    {
        ServiceLocator.Instance.RegisterService<T>(service);
    }

    /// <summary>
    /// 인터페이스 서비스 등록 헬퍼
    /// </summary>
    public static void Register<TInterface, TImplementation>(TImplementation service)
        where TInterface : class
        where TImplementation : class, TInterface
    {
        ServiceLocator.Instance.RegisterService<TInterface, TImplementation>(service);
    }
}