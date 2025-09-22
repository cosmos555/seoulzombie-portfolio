using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading;

/// <summary>
/// 비동기 데이터 로더
/// Coroutine을 대체하여 async/await 패턴을 사용합니다.
/// </summary>
public class AsyncDataLoader : MonoBehaviour
{
    [Header("=== 로딩 설정 ===")]
    public float timeoutSeconds = 30f;
    public int maxRetryCount = 3;
    public float retryDelay = 1f;

    // 싱글톤 인스턴스
    private static AsyncDataLoader _instance;
    public static AsyncDataLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AsyncDataLoader>();
                if (_instance == null)
                {
                    GameObject asyncLoader = new GameObject("AsyncDataLoader");
                    _instance = asyncLoader.AddComponent<AsyncDataLoader>();
                    DontDestroyOnLoad(asyncLoader);
                }
            }
            return _instance;
        }
    }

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
    /// 플레이어 데이터 비동기 로드
    /// </summary>
    public async Task<PlayerDataResult> LoadPlayerDataAsync(string playerId, CancellationToken cancellationToken = default)
    {
        try
        {
            Debug.Log($"플레이어 데이터 로딩 시작: {playerId}");

            // 로컬 데이터 먼저 시도
            var localData = await LoadLocalPlayerDataAsync(playerId, cancellationToken);
            if (localData.IsSuccess)
            {
                Debug.Log("로컬 데이터에서 플레이어 정보 로드 완료");
                return localData;
            }

            // 서버 데이터 로드 시도
            var serverData = await LoadServerPlayerDataAsync(playerId, cancellationToken);
            if (serverData.IsSuccess)
            {
                // 로컬에 캐시 저장
                await SaveLocalPlayerDataAsync(playerId, serverData.Data, cancellationToken);
                Debug.Log("서버에서 플레이어 정보 로드 완료");
                return serverData;
            }

            // 기본 데이터 생성
            var defaultData = CreateDefaultPlayerData(playerId);
            await SaveLocalPlayerDataAsync(playerId, defaultData, cancellationToken);

            return new PlayerDataResult
            {
                IsSuccess = true,
                Data = defaultData,
                Message = "기본 플레이어 데이터 생성됨"
            };
        }
        catch (OperationCanceledException)
        {
            Debug.Log("플레이어 데이터 로딩이 취소되었습니다.");
            return new PlayerDataResult
            {
                IsSuccess = false,
                Message = "로딩 취소됨"
            };
        }
        catch (Exception e)
        {
            Debug.LogError($"플레이어 데이터 로딩 실패: {e.Message}");
            return new PlayerDataResult
            {
                IsSuccess = false,
                Message = $"로딩 실패: {e.Message}"
            };
        }
    }

    /// <summary>
    /// 로컬 플레이어 데이터 로드
    /// </summary>
    private async Task<PlayerDataResult> LoadLocalPlayerDataAsync(string playerId, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(100, cancellationToken); // 파일 I/O 시뮬레이션

            string filePath = GetLocalDataPath(playerId);
            if (System.IO.File.Exists(filePath))
            {
                string jsonData = await System.IO.File.ReadAllTextAsync(filePath, cancellationToken);
                var playerData = JsonUtility.FromJson<PlayerData>(jsonData);

                return new PlayerDataResult
                {
                    IsSuccess = true,
                    Data = playerData,
                    Message = "로컬 데이터 로드 성공"
                };
            }

            return new PlayerDataResult
            {
                IsSuccess = false,
                Message = "로컬 데이터 없음"
            };
        }
        catch (Exception e)
        {
            return new PlayerDataResult
            {
                IsSuccess = false,
                Message = $"로컬 데이터 로드 실패: {e.Message}"
            };
        }
    }

    /// <summary>
    /// 서버 플레이어 데이터 로드
    /// </summary>
    private async Task<PlayerDataResult> LoadServerPlayerDataAsync(string playerId, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < maxRetryCount; attempt++)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                string url = $"https://api.example.com/player/{playerId}";
                var result = await SendWebRequestAsync(url, cancellationToken);

                if (result.IsSuccess)
                {
                    var playerData = JsonUtility.FromJson<PlayerData>(result.Data);
                    return new PlayerDataResult
                    {
                        IsSuccess = true,
                        Data = playerData,
                        Message = "서버 데이터 로드 성공"
                    };
                }

                if (attempt < maxRetryCount - 1)
                {
                    Debug.LogWarning($"서버 요청 실패, 재시도 {attempt + 1}/{maxRetryCount}");
                    await Task.Delay(TimeSpan.FromSeconds(retryDelay * (attempt + 1)), cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청 오류 (시도 {attempt + 1}): {e.Message}");

                if (attempt >= maxRetryCount - 1)
                {
                    return new PlayerDataResult
                    {
                        IsSuccess = false,
                        Message = $"서버 연결 실패: {e.Message}"
                    };
                }
            }
        }

        return new PlayerDataResult
        {
            IsSuccess = false,
            Message = "최대 재시도 횟수 초과"
        };
    }

    /// <summary>
    /// 웹 요청 비동기 전송
    /// </summary>
    private async Task<WebRequestResult> SendWebRequestAsync(string url, CancellationToken cancellationToken)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            // 타임아웃 설정
            request.timeout = Mathf.RoundToInt(timeoutSeconds);

            // 요청 시작
            var operation = request.SendWebRequest();

            // 완료까지 대기
            while (!operation.isDone && !cancellationToken.IsCancellationRequested)
            {
                await Task.Yield();
            }

            cancellationToken.ThrowIfCancellationRequested();

            // 결과 처리
            if (request.result == UnityWebRequest.Result.Success)
            {
                return new WebRequestResult
                {
                    IsSuccess = true,
                    Data = request.downloadHandler.text,
                    StatusCode = request.responseCode
                };
            }
            else
            {
                return new WebRequestResult
                {
                    IsSuccess = false,
                    Message = request.error,
                    StatusCode = request.responseCode
                };
            }
        }
    }

    /// <summary>
    /// 로컬 플레이어 데이터 저장
    /// </summary>
    private async Task SaveLocalPlayerDataAsync(string playerId, PlayerData data, CancellationToken cancellationToken)
    {
        try
        {
            string filePath = GetLocalDataPath(playerId);
            string directory = System.IO.Path.GetDirectoryName(filePath);

            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            string jsonData = JsonUtility.ToJson(data, true);
            await System.IO.File.WriteAllTextAsync(filePath, jsonData, cancellationToken);

            Debug.Log($"로컬 데이터 저장 완료: {filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"로컬 데이터 저장 실패: {e.Message}");
        }
    }

    /// <summary>
    /// 게임 설정 비동기 로드
    /// </summary>
    public async Task<GameConfigResult> LoadGameConfigAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            Debug.Log("게임 설정 로딩 시작");

            // 원격 설정 로드 시도
            var remoteConfig = await LoadRemoteConfigAsync(cancellationToken);
            if (remoteConfig.IsSuccess)
            {
                return remoteConfig;
            }

            // 기본 설정 사용
            var defaultConfig = CreateDefaultGameConfig();
            return new GameConfigResult
            {
                IsSuccess = true,
                Config = defaultConfig,
                Message = "기본 게임 설정 사용"
            };
        }
        catch (OperationCanceledException)
        {
            return new GameConfigResult
            {
                IsSuccess = false,
                Message = "설정 로딩 취소됨"
            };
        }
        catch (Exception e)
        {
            Debug.LogError($"게임 설정 로딩 실패: {e.Message}");
            return new GameConfigResult
            {
                IsSuccess = false,
                Message = $"설정 로딩 실패: {e.Message}"
            };
        }
    }

    /// <summary>
    /// 원격 설정 로드
    /// </summary>
    private async Task<GameConfigResult> LoadRemoteConfigAsync(CancellationToken cancellationToken)
    {
        try
        {
            string url = "https://api.example.com/config/game";
            var result = await SendWebRequestAsync(url, cancellationToken);

            if (result.IsSuccess)
            {
                var config = JsonUtility.FromJson<RemoteGameConfig>(result.Data);
                return new GameConfigResult
                {
                    IsSuccess = true,
                    Config = config,
                    Message = "원격 설정 로드 성공"
                };
            }

            return new GameConfigResult
            {
                IsSuccess = false,
                Message = "원격 설정 로드 실패"
            };
        }
        catch (Exception e)
        {
            Debug.LogError($"원격 설정 로드 오류: {e.Message}");
            return new GameConfigResult
            {
                IsSuccess = false,
                Message = $"원격 설정 오류: {e.Message}"
            };
        }
    }

    /// <summary>
    /// 에셋 번들 비동기 로드
    /// </summary>
    public async Task<AssetBundleResult> LoadAssetBundleAsync(string bundleName, CancellationToken cancellationToken = default)
    {
        try
        {
            Debug.Log($"에셋 번들 로딩 시작: {bundleName}");

            string url = $"https://cdn.example.com/bundles/{bundleName}";
            var request = UnityWebRequestAssetBundle.GetAssetBundle(url);

            var operation = request.SendWebRequest();

            while (!operation.isDone && !cancellationToken.IsCancellationRequested)
            {
                await Task.Yield();
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var assetBundle = DownloadHandlerAssetBundle.GetContent(request);
                return new AssetBundleResult
                {
                    IsSuccess = true,
                    AssetBundle = assetBundle,
                    Message = "에셋 번들 로드 성공"
                };
            }
            else
            {
                return new AssetBundleResult
                {
                    IsSuccess = false,
                    Message = $"에셋 번들 로드 실패: {request.error}"
                };
            }
        }
        catch (OperationCanceledException)
        {
            return new AssetBundleResult
            {
                IsSuccess = false,
                Message = "에셋 번들 로딩 취소됨"
            };
        }
        catch (Exception e)
        {
            Debug.LogError($"에셋 번들 로딩 오류: {e.Message}");
            return new AssetBundleResult
            {
                IsSuccess = false,
                Message = $"로딩 오류: {e.Message}"
            };
        }
    }

    /// <summary>
    /// 로컬 데이터 경로 생성
    /// </summary>
    private string GetLocalDataPath(string playerId)
    {
        return System.IO.Path.Combine(Application.persistentDataPath, "PlayerData", $"{playerId}.json");
    }

    /// <summary>
    /// 기본 플레이어 데이터 생성
    /// </summary>
    private PlayerData CreateDefaultPlayerData(string playerId)
    {
        return new PlayerData
        {
            PlayerId = playerId,
            Level = 1,
            Experience = 0,
            Gold = 1000,
            CreatedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 기본 게임 설정 생성
    /// </summary>
    private RemoteGameConfig CreateDefaultGameConfig()
    {
        return new RemoteGameConfig
        {
            MaxLevel = 100,
            BaseExpRequirement = 100,
            GoldMultiplier = 1.0f,
            DropRateMultiplier = 1.0f
        };
    }
}

// 데이터 구조체들
[Serializable]
public class PlayerData
{
    public string PlayerId;
    public int Level;
    public long Experience;
    public long Gold;
    public DateTime CreatedAt;
}

[Serializable]
public class RemoteGameConfig
{
    public int MaxLevel;
    public int BaseExpRequirement;
    public float GoldMultiplier;
    public float DropRateMultiplier;
}

// 결과 구조체들
public struct PlayerDataResult
{
    public bool IsSuccess;
    public PlayerData Data;
    public string Message;
}

public struct GameConfigResult
{
    public bool IsSuccess;
    public RemoteGameConfig Config;
    public string Message;
}

public struct WebRequestResult
{
    public bool IsSuccess;
    public string Data;
    public string Message;
    public long StatusCode;
}

public struct AssetBundleResult
{
    public bool IsSuccess;
    public AssetBundle AssetBundle;
    public string Message;
}