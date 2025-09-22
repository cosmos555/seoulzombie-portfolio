using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 전역 풀 관리자
/// 모든 오브젝트 풀을 중앙에서 관리하고 성능을 모니터링합니다.
/// </summary>
public class PoolManager : MonoBehaviour
{
    [Header("풀 설정")]
    public int defaultPoolSize = 20;
    public int maxPoolSize = 100;
    public bool autoExpand = true;
    public bool enablePoolMonitoring = true;

    [Header("자동 정리 설정")]
    public bool enableAutoCleanup = true;
    public float cleanupInterval = 30f;
    public float unusedThreshold = 60f; // 60초 동안 사용되지 않으면 정리

    // 풀 저장소
    private readonly Dictionary<string, IObjectPool> pools = new Dictionary<string, IObjectPool>();
    private readonly Dictionary<string, PoolUsageStats> usageStats = new Dictionary<string, PoolUsageStats>();

    // 성능 모니터링
    private float lastCleanupTime;
    private int totalObjectsCreated;
    private int totalObjectsReused;

    private void Start()
    {
        if (enableAutoCleanup)
        {
            InvokeRepeating(nameof(PerformAutoCleanup), cleanupInterval, cleanupInterval);
        }
    }

    /// <summary>
    /// 풀 등록
    /// </summary>
    public void RegisterPool<T>(string poolName, T prefab, int initialSize = -1, int maxSize = -1) where T : Component
    {
        if (pools.ContainsKey(poolName))
        {
            Debug.LogWarning($"풀 '{poolName}'이 이미 등록되어 있습니다.");
            return;
        }

        if (initialSize < 0) initialSize = defaultPoolSize;
        if (maxSize < 0) maxSize = maxPoolSize;

        Transform poolParent = CreatePoolParent(poolName);
        var pool = new OptimizedObjectPool<T>(prefab, poolParent, initialSize, maxSize, autoExpand);
        pools[poolName] = new ObjectPoolWrapper<T>(pool);

        usageStats[poolName] = new PoolUsageStats();

        Debug.Log($"풀 등록: {poolName} (초기: {initialSize}, 최대: {maxSize})");
    }

    /// <summary>
    /// 풀에서 객체 가져오기
    /// </summary>
    public T Get<T>(string poolName) where T : Component
    {
        if (!pools.TryGetValue(poolName, out IObjectPool pool))
        {
            Debug.LogError($"풀 '{poolName}'을 찾을 수 없습니다.");
            return null;
        }

        if (pool is ObjectPoolWrapper<T> typedPool)
        {
            T obj = typedPool.Get();
            if (obj != null)
            {
                UpdateUsageStats(poolName, true);
                return obj;
            }
        }

        Debug.LogError($"풀 '{poolName}'의 타입이 {typeof(T).Name}과 일치하지 않습니다.");
        return null;
    }

    /// <summary>
    /// 특정 위치에서 객체 가져오기
    /// </summary>
    public T Get<T>(string poolName, Vector3 position) where T : Component
    {
        T obj = Get<T>(poolName);
        if (obj != null)
        {
            obj.transform.position = position;
        }
        return obj;
    }

    /// <summary>
    /// 특정 위치와 회전으로 객체 가져오기
    /// </summary>
    public T Get<T>(string poolName, Vector3 position, Quaternion rotation) where T : Component
    {
        T obj = Get<T>(poolName, position);
        if (obj != null)
        {
            obj.transform.rotation = rotation;
        }
        return obj;
    }

    /// <summary>
    /// 객체를 풀로 반환
    /// </summary>
    public void Return<T>(string poolName, T obj) where T : Component
    {
        if (obj == null) return;

        if (!pools.TryGetValue(poolName, out IObjectPool pool))
        {
            Debug.LogError($"풀 '{poolName}'을 찾을 수 없습니다.");
            return;
        }

        if (pool is ObjectPoolWrapper<T> typedPool)
        {
            typedPool.Return(obj);
            UpdateUsageStats(poolName, false);
        }
        else
        {
            Debug.LogError($"풀 '{poolName}'의 타입이 {typeof(T).Name}과 일치하지 않습니다.");
        }
    }

    /// <summary>
    /// 자동으로 객체 반환 (지연 시간 후)
    /// </summary>
    public void ReturnAfterDelay<T>(string poolName, T obj, float delay) where T : Component
    {
        if (obj != null)
        {
            StartCoroutine(ReturnAfterDelayCoroutine(poolName, obj, delay));
        }
    }

    /// <summary>
    /// 지연 반환 코루틴
    /// </summary>
    private System.Collections.IEnumerator ReturnAfterDelayCoroutine<T>(string poolName, T obj, float delay) where T : Component
    {
        yield return new WaitForSeconds(delay);
        if (obj != null && obj.gameObject.activeInHierarchy)
        {
            Return(poolName, obj);
        }
    }

    /// <summary>
    /// 특정 풀의 모든 객체 반환
    /// </summary>
    public void ReturnAll(string poolName)
    {
        if (pools.TryGetValue(poolName, out IObjectPool pool))
        {
            pool.ReturnAll();
        }
    }

    /// <summary>
    /// 모든 풀의 모든 객체 반환
    /// </summary>
    public void ReturnAllPools()
    {
        foreach (var pool in pools.Values)
        {
            pool.ReturnAll();
        }
    }

    /// <summary>
    /// 풀 제거
    /// </summary>
    public void UnregisterPool(string poolName)
    {
        if (pools.TryGetValue(poolName, out IObjectPool pool))
        {
            pool.Clear();
            pools.Remove(poolName);
            usageStats.Remove(poolName);

            // 풀 부모 객체 제거
            Transform poolParent = transform.Find(poolName);
            if (poolParent != null)
            {
                DestroyImmediate(poolParent.gameObject);
            }

            Debug.Log($"풀 제거: {poolName}");
        }
    }

    /// <summary>
    /// 풀 상태 정보 가져오기
    /// </summary>
    public PoolStats GetPoolStats(string poolName)
    {
        if (pools.TryGetValue(poolName, out IObjectPool pool))
        {
            return pool.GetStats();
        }
        return default;
    }

    /// <summary>
    /// 모든 풀 상태 정보 가져오기
    /// </summary>
    public Dictionary<string, PoolStats> GetAllPoolStats()
    {
        var allStats = new Dictionary<string, PoolStats>();
        foreach (var kvp in pools)
        {
            allStats[kvp.Key] = kvp.Value.GetStats();
        }
        return allStats;
    }

    /// <summary>
    /// 사용량 통계 업데이트
    /// </summary>
    private void UpdateUsageStats(string poolName, bool isGet)
    {
        if (!usageStats.TryGetValue(poolName, out PoolUsageStats stats))
        {
            stats = new PoolUsageStats();
            usageStats[poolName] = stats;
        }

        stats.lastUsedTime = Time.time;

        if (isGet)
        {
            stats.getCount++;
            if (stats.getCount == 1)
            {
                totalObjectsCreated++;
            }
            else
            {
                totalObjectsReused++;
            }
        }
        else
        {
            stats.returnCount++;
        }
    }

    /// <summary>
    /// 자동 정리 수행
    /// </summary>
    private void PerformAutoCleanup()
    {
        if (!enableAutoCleanup) return;

        float currentTime = Time.time;
        var poolsToCleanup = new List<string>();

        foreach (var kvp in usageStats)
        {
            if (currentTime - kvp.Value.lastUsedTime > unusedThreshold)
            {
                poolsToCleanup.Add(kvp.Key);
            }
        }

        foreach (string poolName in poolsToCleanup)
        {
            if (pools.TryGetValue(poolName, out IObjectPool pool))
            {
                pool.ReturnAll();
                Debug.Log($"자동 정리 수행: {poolName}");
            }
        }

        lastCleanupTime = currentTime;
    }

    /// <summary>
    /// 풀 부모 객체 생성
    /// </summary>
    private Transform CreatePoolParent(string poolName)
    {
        GameObject poolParent = new GameObject(poolName);
        poolParent.transform.SetParent(transform);
        return poolParent.transform;
    }

    /// <summary>
    /// 성능 보고서 출력
    /// </summary>
    public void LogPerformanceReport()
    {
        Debug.Log("=== 풀 성능 보고서 ===");
        Debug.Log($"총 생성된 객체: {totalObjectsCreated}");
        Debug.Log($"총 재사용된 객체: {totalObjectsReused}");
        Debug.Log($"재사용률: {(totalObjectsReused / (float)(totalObjectsCreated + totalObjectsReused) * 100):F1}%");

        foreach (var kvp in pools)
        {
            var stats = kvp.Value.GetStats();
            Debug.Log($"풀 '{kvp.Key}': 활성 {stats.ActiveCount}, 사용가능 {stats.AvailableCount}, 사용률 {stats.UsageRatio:F1}%");
        }
        Debug.Log("==================");
    }

    private void OnDestroy()
    {
        foreach (var pool in pools.Values)
        {
            pool.Clear();
        }
        pools.Clear();
        usageStats.Clear();
    }

    /// <summary>
    /// 에디터용 디버그 정보
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (enablePoolMonitoring && Application.isPlaying)
        {
            // 풀 상태를 시각적으로 표시
            // 풀 사용률에 따른 기즈모 색상 변경 예정
        }
    }
}

/// <summary>
/// 풀 사용량 통계
/// </summary>
public class PoolUsageStats
{
    public float lastUsedTime;
    public int getCount;
    public int returnCount;
}

/// <summary>
/// 풀 인터페이스
/// </summary>
public interface IObjectPool
{
    void ReturnAll();
    void Clear();
    PoolStats GetStats();
}

/// <summary>
/// 타입 안전한 풀 래퍼
/// </summary>
public class ObjectPoolWrapper<T> : IObjectPool where T : Component
{
    private readonly OptimizedObjectPool<T> pool;

    public ObjectPoolWrapper(OptimizedObjectPool<T> pool)
    {
        this.pool = pool;
    }

    public T Get() => pool.Get();
    public T Get(Vector3 position) => pool.Get(position);
    public T Get(Vector3 position, Quaternion rotation) => pool.Get(position, rotation);
    public void Return(T obj) => pool.Return(obj);
    public void ReturnAll() => pool.ReturnAll();
    public void Clear() => pool.Clear();
    public PoolStats GetStats() => pool.GetStats();
}