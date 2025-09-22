using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 설정 관리자
/// 모든 ScriptableObject 설정들을 중앙에서 관리합니다.
/// </summary>
public class ConfigManager : MonoBehaviour
{
    [Header("=== 설정 파일들 ===")]
    public GameConfig gameConfig;
    public PlayerConfig playerConfig;

    [Header("=== 설정 로딩 ===")]
    public bool loadConfigsOnStart = true;
    public bool validateConfigsOnLoad = true;

    // 싱글톤 인스턴스
    private static ConfigManager _instance;
    public static ConfigManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ConfigManager>();
                if (_instance == null)
                {
                    GameObject configManager = new GameObject("ConfigManager");
                    _instance = configManager.AddComponent<ConfigManager>();
                    DontDestroyOnLoad(configManager);
                }
            }
            return _instance;
        }
    }

    // 설정 딕셔너리 (타입별 빠른 접근)
    private Dictionary<System.Type, ScriptableObject> configCache = new Dictionary<System.Type, ScriptableObject>();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (loadConfigsOnStart)
            {
                LoadAllConfigs();
            }
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 모든 설정 로딩
    /// </summary>
    public void LoadAllConfigs()
    {
        LoadDefaultConfigs();
        LoadCustomConfigs();

        if (validateConfigsOnLoad)
        {
            ValidateAllConfigs();
        }

        CacheConfigs();
        Debug.Log("모든 설정이 로딩되었습니다.");
    }

    /// <summary>
    /// 기본 설정들 로딩
    /// </summary>
    private void LoadDefaultConfigs()
    {
        // 기본 설정이 없으면 Resources에서 로드
        if (gameConfig == null)
        {
            gameConfig = LoadConfigFromResources<GameConfig>("Configs/GameConfig");
        }

        if (playerConfig == null)
        {
            playerConfig = LoadConfigFromResources<PlayerConfig>("Configs/PlayerConfig");
        }
    }

    /// <summary>
    /// 커스텀 설정들 로딩
    /// </summary>
    private void LoadCustomConfigs()
    {
        // 추가 설정들을 동적으로 로드
        var customConfigs = Resources.LoadAll<ScriptableObject>("Configs/Custom");
        foreach (var config in customConfigs)
        {
            System.Type configType = config.GetType();
            if (!configCache.ContainsKey(configType))
            {
                configCache[configType] = config;
                Debug.Log($"커스텀 설정 로드: {configType.Name}");
            }
        }
    }

    /// <summary>
    /// Resources에서 설정 로드
    /// </summary>
    private T LoadConfigFromResources<T>(string path) where T : ScriptableObject
    {
        T config = Resources.Load<T>(path);
        if (config == null)
        {
            Debug.LogWarning($"설정 파일을 찾을 수 없습니다: {path}");
            // 기본 설정 생성
            config = CreateDefaultConfig<T>();
        }
        return config;
    }

    /// <summary>
    /// 기본 설정 생성
    /// </summary>
    private T CreateDefaultConfig<T>() where T : ScriptableObject
    {
        T config = ScriptableObject.CreateInstance<T>();

        // 기본값 설정
        if (config is GameConfig gameConf)
        {
            gameConf.ResetToDefault();
        }
        else if (config is PlayerConfig playerConf)
        {
            playerConf.ResetToDefault();
        }

        Debug.Log($"기본 설정 생성: {typeof(T).Name}");
        return config;
    }

    /// <summary>
    /// 설정들을 캐시에 저장
    /// </summary>
    private void CacheConfigs()
    {
        if (gameConfig != null)
            configCache[typeof(GameConfig)] = gameConfig;

        if (playerConfig != null)
            configCache[typeof(PlayerConfig)] = playerConfig;
    }

    /// <summary>
    /// 모든 설정 유효성 검사
    /// </summary>
    private void ValidateAllConfigs()
    {
        gameConfig?.ValidateSettings();
        playerConfig?.ValidateSettings();

        foreach (var config in configCache.Values)
        {
            if (config is IValidatable validatable)
            {
                validatable.Validate();
            }
        }
    }

    /// <summary>
    /// 설정 가져오기 (제네릭)
    /// </summary>
    public T GetConfig<T>() where T : ScriptableObject
    {
        System.Type configType = typeof(T);

        if (configCache.TryGetValue(configType, out ScriptableObject config))
        {
            return config as T;
        }

        // 캐시에 없으면 직접 참조에서 가져오기
        if (configType == typeof(GameConfig))
            return gameConfig as T;
        if (configType == typeof(PlayerConfig))
            return playerConfig as T;

        Debug.LogWarning($"설정을 찾을 수 없습니다: {configType.Name}");
        return null;
    }

    /// <summary>
    /// 게임 설정 가져오기
    /// </summary>
    public GameConfig GetGameConfig()
    {
        return gameConfig ?? GetConfig<GameConfig>();
    }

    /// <summary>
    /// 플레이어 설정 가져오기
    /// </summary>
    public PlayerConfig GetPlayerConfig()
    {
        return playerConfig ?? GetConfig<PlayerConfig>();
    }

    /// <summary>
    /// 설정 업데이트
    /// </summary>
    public void UpdateConfig<T>(T newConfig) where T : ScriptableObject
    {
        System.Type configType = typeof(T);
        configCache[configType] = newConfig;

        if (configType == typeof(GameConfig))
            gameConfig = newConfig as GameConfig;
        else if (configType == typeof(PlayerConfig))
            playerConfig = newConfig as PlayerConfig;

        Debug.Log($"설정 업데이트: {configType.Name}");
    }

    /// <summary>
    /// 설정을 기본값으로 리셋
    /// </summary>
    public void ResetToDefaults()
    {
        gameConfig?.ResetToDefault();
        playerConfig?.ResetToDefault();

        foreach (var config in configCache.Values)
        {
            if (config is IResettable resettable)
            {
                resettable.ResetToDefault();
            }
        }

        Debug.Log("모든 설정이 기본값으로 리셋되었습니다.");
    }

    /// <summary>
    /// 설정 저장 (에디터 전용)
    /// </summary>
    [ContextMenu("Save All Configs")]
    public void SaveAllConfigs()
    {
#if UNITY_EDITOR
        if (gameConfig != null)
        {
            UnityEditor.EditorUtility.SetDirty(gameConfig);
        }

        if (playerConfig != null)
        {
            UnityEditor.EditorUtility.SetDirty(playerConfig);
        }

        foreach (var config in configCache.Values)
        {
            if (config != null)
            {
                UnityEditor.EditorUtility.SetDirty(config);
            }
        }

        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log("모든 설정이 저장되었습니다.");
#endif
    }

    /// <summary>
    /// 설정 정보 출력
    /// </summary>
    [ContextMenu("Log Config Info")]
    public void LogConfigInfo()
    {
        Debug.Log("=== 설정 관리자 정보 ===");
        Debug.Log($"게임 설정: {(gameConfig != null ? "로드됨" : "없음")}");
        Debug.Log($"플레이어 설정: {(playerConfig != null ? "로드됨" : "없음")}");
        Debug.Log($"캐시된 설정 수: {configCache.Count}");

        foreach (var kvp in configCache)
        {
            Debug.Log($"- {kvp.Key.Name}: {kvp.Value.name}");
        }
        Debug.Log("===================");
    }

    /// <summary>
    /// 런타임에서 설정 변경 사항 적용
    /// </summary>
    public void ApplyRuntimeChanges()
    {
        // 게임 설정 적용
        if (gameConfig != null)
        {
            // 프레임레이트 설정
            Application.targetFrameRate = gameConfig.targetFrameRate;
            QualitySettings.vSyncCount = gameConfig.enableVSync ? 1 : 0;

            // 품질 설정
            QualitySettings.SetQualityLevel(gameConfig.qualityLevel);

            // 사운드 설정
            AudioListener.volume = gameConfig.masterVolume;
        }

        Debug.Log("런타임 설정 변경사항이 적용되었습니다.");
    }

    private void OnDestroy()
    {
        configCache?.Clear();
    }
}

/// <summary>
/// 유효성 검사 인터페이스
/// </summary>
public interface IValidatable
{
    void Validate();
}

/// <summary>
/// 리셋 가능 인터페이스
/// </summary>
public interface IResettable
{
    void ResetToDefault();
}