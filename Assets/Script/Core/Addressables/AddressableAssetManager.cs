using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using System.Threading;

/// <summary>
/// Addressable Assets 관리자
/// 동적 에셋 로딩과 메모리 관리를 최적화하여 제공합니다.
/// </summary>
public class AddressableAssetManager : MonoBehaviour
{
    [Header("=== 캐시 설정 ===")]
    public int maxCacheSize = 100;
    public float cacheCleanupInterval = 60f;
    public bool enableAutomaticCleanup = true;

    [Header("=== 프리로딩 설정 ===")]
    public bool enablePreloading = true;
    public string[] preloadLabels = { "essential", "ui", "player" };

    [Header("=== 성능 설정 ===")]
    public int maxConcurrentLoads = 5;
    public float loadTimeoutSeconds = 30f;

    // 싱글톤 인스턴스
    private static AddressableAssetManager _instance;
    public static AddressableAssetManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AddressableAssetManager>();
                if (_instance == null)
                {
                    GameObject manager = new GameObject("AddressableAssetManager");
                    _instance = manager.AddComponent<AddressableAssetManager>();
                    DontDestroyOnLoad(manager);
                }
            }
            return _instance;
        }
    }

    // 캐시 및 상태 관리
    private Dictionary<string, CachedAsset> assetCache = new Dictionary<string, CachedAsset>();
    private Dictionary<string, AsyncOperationHandle> activeOperations = new Dictionary<string, AsyncOperationHandle>();
    private Queue<LoadRequest> loadQueue = new Queue<LoadRequest>();
    private int currentConcurrentLoads = 0;

    // 통계
    private AssetLoadingStats stats = new AssetLoadingStats();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeManager();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 관리자 초기화
    /// </summary>
    private async void InitializeManager()
    {
        // Addressable 시스템 초기화
        await Addressables.InitializeAsync();

        // 자동 정리 설정
        if (enableAutomaticCleanup)
        {
            InvokeRepeating(nameof(PerformCacheCleanup), cacheCleanupInterval, cacheCleanupInterval);
        }

        // 필수 에셋 프리로딩
        if (enablePreloading)
        {
            _ = PreloadEssentialAssets();
        }

        Debug.Log("Addressable Asset Manager 초기화 완료");
    }

    /// <summary>
    /// 비동기 에셋 로드
    /// </summary>
    public async Task<T> LoadAssetAsync<T>(string address, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // 캐시 확인
            if (assetCache.TryGetValue(address, out CachedAsset cachedAsset))
            {
                cachedAsset.lastAccessTime = Time.time;
                cachedAsset.accessCount++;
                stats.cacheHits++;

                if (cachedAsset.asset is T result)
                {
                    return result;
                }
            }

            // 이미 로딩 중인지 확인
            if (activeOperations.ContainsKey(address))
            {
                Debug.LogWarning($"에셋이 이미 로딩 중입니다: {address}");
                return null;
            }

            // 동시 로딩 제한 확인
            while (currentConcurrentLoads >= maxConcurrentLoads)
            {
                await Task.Yield();
                cancellationToken.ThrowIfCancellationRequested();
            }

            currentConcurrentLoads++;
            stats.totalLoads++;

            // 로딩 시작
            var operation = Addressables.LoadAssetAsync<T>(address);
            activeOperations[address] = operation;

            // 타임아웃 처리
            var loadTask = operation.Task;
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(loadTimeoutSeconds), cancellationToken);

            var completedTask = await Task.WhenAny(loadTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                Addressables.Release(operation);
                activeOperations.Remove(address);
                currentConcurrentLoads--;
                throw new TimeoutException($"에셋 로딩 타임아웃: {address}");
            }

            cancellationToken.ThrowIfCancellationRequested();

            // 로딩 완료 처리
            T asset = await loadTask;
            activeOperations.Remove(address);
            currentConcurrentLoads--;

            if (operation.Status == AsyncOperationStatus.Succeeded)
            {
                // 캐시에 저장
                AddToCache(address, asset, operation);
                stats.successfulLoads++;
                return asset;
            }
            else
            {
                Debug.LogError($"에셋 로딩 실패: {address}, 오류: {operation.OperationException}");
                stats.failedLoads++;
                return null;
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"에셋 로딩 취소됨: {address}");
            return null;
        }
        catch (Exception e)
        {
            Debug.LogError($"에셋 로딩 오류: {address}, 오류: {e.Message}");
            stats.failedLoads++;
            return null;
        }
    }

    /// <summary>
    /// 게임 오브젝트 인스턴스화
    /// </summary>
    public async Task<GameObject> InstantiateAsync(string address, Transform parent = null,
                                                   CancellationToken cancellationToken = default)
    {
        try
        {
            while (currentConcurrentLoads >= maxConcurrentLoads)
            {
                await Task.Yield();
                cancellationToken.ThrowIfCancellationRequested();
            }

            currentConcurrentLoads++;
            stats.totalLoads++;

            var operation = Addressables.InstantiateAsync(address, parent);
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(loadTimeoutSeconds), cancellationToken);

            var completedTask = await Task.WhenAny(operation.Task, timeoutTask);

            if (completedTask == timeoutTask)
            {
                Addressables.Release(operation);
                currentConcurrentLoads--;
                throw new TimeoutException($"인스턴스화 타임아웃: {address}");
            }

            cancellationToken.ThrowIfCancellationRequested();

            GameObject instance = await operation.Task;
            currentConcurrentLoads--;

            if (operation.Status == AsyncOperationStatus.Succeeded)
            {
                // 인스턴스는 별도 추적
                TrackInstance(address, instance, operation);
                stats.successfulLoads++;
                return instance;
            }
            else
            {
                Debug.LogError($"인스턴스화 실패: {address}, 오류: {operation.OperationException}");
                stats.failedLoads++;
                return null;
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"인스턴스화 취소됨: {address}");
            return null;
        }
        catch (Exception e)
        {
            Debug.LogError($"인스턴스화 오류: {address}, 오류: {e.Message}");
            stats.failedLoads++;
            return null;
        }
    }

    /// <summary>
    /// 레이블로 에셋들 일괄 로드
    /// </summary>
    public async Task<IList<T>> LoadAssetsByLabelAsync<T>(string label, CancellationToken cancellationToken = default)
    {
        try
        {
            while (currentConcurrentLoads >= maxConcurrentLoads)
            {
                await Task.Yield();
                cancellationToken.ThrowIfCancellationRequested();
            }

            currentConcurrentLoads++;
            var operation = Addressables.LoadAssetsAsync<T>(label, null);

            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(loadTimeoutSeconds), cancellationToken);
            var completedTask = await Task.WhenAny(operation.Task, timeoutTask);

            if (completedTask == timeoutTask)
            {
                Addressables.Release(operation);
                currentConcurrentLoads--;
                throw new TimeoutException($"레이블 로딩 타임아웃: {label}");
            }

            cancellationToken.ThrowIfCancellationRequested();

            var assets = await operation.Task;
            currentConcurrentLoads--;

            if (operation.Status == AsyncOperationStatus.Succeeded)
            {
                // 각 에셋을 캐시에 추가
                foreach (var asset in assets)
                {
                    string address = GetAddressFromAsset(asset);
                    if (!string.IsNullOrEmpty(address))
                    {
                        AddToCache(address, asset, operation);
                    }
                }

                stats.successfulLoads++;
                return assets;
            }
            else
            {
                Debug.LogError($"레이블 로딩 실패: {label}, 오류: {operation.OperationException}");
                stats.failedLoads++;
                return null;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"레이블 로딩 오류: {label}, 오류: {e.Message}");
            stats.failedLoads++;
            return null;
        }
    }

    /// <summary>
    /// 필수 에셋들 프리로딩
    /// </summary>
    private async Task PreloadEssentialAssets()
    {
        Debug.Log("필수 에셋 프리로딩 시작");

        foreach (string label in preloadLabels)
        {
            try
            {
                await LoadAssetsByLabelAsync<GameObject>(label);
                Debug.Log($"프리로딩 완료: {label}");
            }
            catch (Exception e)
            {
                Debug.LogError($"프리로딩 실패: {label}, 오류: {e.Message}");
            }
        }

        Debug.Log("필수 에셋 프리로딩 완료");
    }

    /// <summary>
    /// 에셋을 캐시에 추가
    /// </summary>
    private void AddToCache(string address, object asset, AsyncOperationHandle operation)
    {
        // 캐시 크기 제한
        if (assetCache.Count >= maxCacheSize)
        {
            RemoveOldestCacheEntry();
        }

        var cachedAsset = new CachedAsset
        {
            address = address,
            asset = asset,
            operation = operation,
            loadTime = Time.time,
            lastAccessTime = Time.time,
            accessCount = 1
        };

        assetCache[address] = cachedAsset;
    }

    /// <summary>
    /// 인스턴스 추적
    /// </summary>
    private void TrackInstance(string address, GameObject instance, AsyncOperationHandle operation)
    {
        var tracker = instance.AddComponent<AddressableInstanceTracker>();
        tracker.Initialize(address, operation);
    }

    /// <summary>
    /// 가장 오래된 캐시 항목 제거
    /// </summary>
    private void RemoveOldestCacheEntry()
    {
        string oldestKey = null;
        float oldestTime = float.MaxValue;

        foreach (var kvp in assetCache)
        {
            if (kvp.Value.lastAccessTime < oldestTime)
            {
                oldestTime = kvp.Value.lastAccessTime;
                oldestKey = kvp.Key;
            }
        }

        if (oldestKey != null)
        {
            ReleaseAsset(oldestKey);
        }
    }

    /// <summary>
    /// 에셋 해제
    /// </summary>
    public void ReleaseAsset(string address)
    {
        if (assetCache.TryGetValue(address, out CachedAsset cachedAsset))
        {
            Addressables.Release(cachedAsset.operation);
            assetCache.Remove(address);
            stats.releasedAssets++;
        }
    }

    /// <summary>
    /// 인스턴스 해제
    /// </summary>
    public void ReleaseInstance(GameObject instance)
    {
        if (instance != null)
        {
            var tracker = instance.GetComponent<AddressableInstanceTracker>();
            if (tracker != null)
            {
                Addressables.ReleaseInstance(tracker.Operation);
                stats.releasedAssets++;
            }
            else
            {
                Debug.LogWarning("Addressable 인스턴스가 아닌 객체를 해제하려고 시도했습니다.");
            }
        }
    }

    /// <summary>
    /// 캐시 정리
    /// </summary>
    private void PerformCacheCleanup()
    {
        var keysToRemove = new List<string>();
        float currentTime = Time.time;

        foreach (var kvp in assetCache)
        {
            // 5분 이상 사용되지 않은 에셋 제거
            if (currentTime - kvp.Value.lastAccessTime > 300f)
            {
                keysToRemove.Add(kvp.Key);
            }
        }

        foreach (string key in keysToRemove)
        {
            ReleaseAsset(key);
        }

        if (keysToRemove.Count > 0)
        {
            Debug.Log($"캐시 정리 완료: {keysToRemove.Count}개 에셋 해제");
        }
    }

    /// <summary>
    /// 에셋에서 주소 추출
    /// </summary>
    private string GetAddressFromAsset(object asset)
    {
        if (asset == null) return string.Empty;

        // Unity Object의 경우 name 사용
        if (asset is UnityEngine.Object unityObj)
        {
            return unityObj.name;
        }

        // 기타 경우 ToString() 사용
        return asset.ToString();
    }

    /// <summary>
    /// 로딩 통계 가져오기
    /// </summary>
    public AssetLoadingStats GetLoadingStats()
    {
        stats.currentCacheSize = assetCache.Count;
        stats.cacheHitRatio = stats.totalLoads > 0 ? (float)stats.cacheHits / stats.totalLoads : 0f;
        return stats;
    }

    /// <summary>
    /// 모든 캐시 정리
    /// </summary>
    [ContextMenu("Clear All Cache")]
    public void ClearAllCache()
    {
        var keysToRemove = new List<string>(assetCache.Keys);
        foreach (string key in keysToRemove)
        {
            ReleaseAsset(key);
        }

        Debug.Log($"모든 캐시 정리 완료: {keysToRemove.Count}개 에셋 해제");
    }

    /// <summary>
    /// 특정 레이블의 모든 에셋 프리로드
    /// </summary>
    public async Task<bool> PreloadAssetsByLabelAsync(string label, CancellationToken cancellationToken = default)
    {
        try
        {
            var locations = await Addressables.LoadResourceLocationsAsync(label);

            foreach (var location in locations)
            {
                await LoadAssetAsync<UnityEngine.Object>(location.PrimaryKey, cancellationToken);
            }

            Debug.Log($"레이블 프리로딩 완료: {label} ({locations.Count}개 에셋)");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"레이블 프리로딩 실패: {label}, 오류: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// 에셋 다운로드 크기 확인
    /// </summary>
    public async Task<long> GetDownloadSizeAsync(string address)
    {
        try
        {
            var sizeOperation = Addressables.GetDownloadSizeAsync(address);
            return await sizeOperation.Task;
        }
        catch (Exception e)
        {
            Debug.LogError($"다운로드 크기 확인 실패: {address}, 오류: {e.Message}");
            return -1;
        }
    }

    /// <summary>
    /// 에셋 존재 여부 확인
    /// </summary>
    public async Task<bool> AssetExistsAsync(string address)
    {
        try
        {
            var locations = await Addressables.LoadResourceLocationsAsync(address);
            return locations.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    private void OnDestroy()
    {
        ClearAllCache();
    }
}

/// <summary>
/// 캐시된 에셋 정보
/// </summary>
[Serializable]
public class CachedAsset
{
    public string address;
    public object asset;
    public AsyncOperationHandle operation;
    public float loadTime;
    public float lastAccessTime;
    public int accessCount;
}

/// <summary>
/// 로딩 요청 정보
/// </summary>
[Serializable]
public class LoadRequest
{
    public string address;
    public Type assetType;
    public Action<object> onComplete;
    public Action<string> onError;
}

/// <summary>
/// 에셋 로딩 통계
/// </summary>
[Serializable]
public class AssetLoadingStats
{
    public int totalLoads;
    public int successfulLoads;
    public int failedLoads;
    public int cacheHits;
    public int releasedAssets;
    public int currentCacheSize;
    public float cacheHitRatio;
}

/// <summary>
/// Addressable 인스턴스 추적 컴포넌트
/// </summary>
public class AddressableInstanceTracker : MonoBehaviour
{
    public string Address { get; private set; }
    public AsyncOperationHandle Operation { get; private set; }

    public void Initialize(string address, AsyncOperationHandle operation)
    {
        Address = address;
        Operation = operation;
    }

    private void OnDestroy()
    {
        // 인스턴스가 파괴될 때 자동으로 해제
        if (Operation.IsValid())
        {
            AddressableAssetManager.Instance?.ReleaseInstance(gameObject);
        }
    }
}