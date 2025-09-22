using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// 메모리 최적화 관리자
/// GC 할당을 최소화하고 메모리 사용량을 최적화합니다.
/// </summary>
public class MemoryOptimizer : MonoBehaviour
{
    [Header("=== GC 설정 ===")]
    public bool enableGCOptimization = true;
    public float gcCollectionInterval = 30f;
    public int maxFrameAllocations = 1024 * 1024; // 1MB per frame

    [Header("=== 오브젝트 풀링 ===")]
    public bool enableStringPooling = true;
    public bool enableListPooling = true;
    public bool enableArrayPooling = true;

    [Header("=== 모니터링 ===")]
    public bool enableMemoryMonitoring = true;
    public float monitoringInterval = 5f;

    [Header("=== 고급 최적화 ===")]
    public bool enableTextureCompression = true;
    public bool enableAudioCompression = true;
    public bool enableMeshOptimization = true;
    public int maxCachedTextures = 50;

    // 싱글톤 인스턴스
    private static MemoryOptimizer _instance;
    public static MemoryOptimizer Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<MemoryOptimizer>();
                if (_instance == null)
                {
                    GameObject memoryOptimizer = new GameObject("MemoryOptimizer");
                    _instance = memoryOptimizer.AddComponent<MemoryOptimizer>();
                    DontDestroyOnLoad(memoryOptimizer);
                }
            }
            return _instance;
        }
    }

    // 메모리 풀들
    private StringPool stringPool;
    private ListPool listPool;
    private ArrayPool arrayPool;

    // 메모리 모니터링
    private MemoryMonitor memoryMonitor;
    private float lastGCTime;
    private long lastFrameAllocations;

    // 고급 최적화
    private TextureCache textureCache;
    private MeshOptimizer meshOptimizer;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeOptimizer();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 최적화 시스템 초기화
    /// </summary>
    private void InitializeOptimizer()
    {
        // 풀들 초기화
        if (enableStringPooling)
            stringPool = new StringPool();

        if (enableListPooling)
            listPool = new ListPool();

        if (enableArrayPooling)
            arrayPool = new ArrayPool();

        // 메모리 모니터 초기화
        if (enableMemoryMonitoring)
        {
            memoryMonitor = new MemoryMonitor();
            InvokeRepeating(nameof(MonitorMemory), monitoringInterval, monitoringInterval);
        }

        // GC 최적화
        if (enableGCOptimization)
        {
            InvokeRepeating(nameof(OptimizeGC), gcCollectionInterval, gcCollectionInterval);
        }

        // 고급 최적화 초기화
        if (enableTextureCompression)
        {
            textureCache = new TextureCache(maxCachedTextures);
        }

        if (enableMeshOptimization)
        {
            meshOptimizer = new MeshOptimizer();
        }

        Debug.Log("메모리 최적화 시스템이 초기화되었습니다.");
    }

    private void Update()
    {
        if (enableGCOptimization)
        {
            CheckFrameAllocations();
        }
    }

    /// <summary>
    /// 프레임별 할당량 체크
    /// </summary>
    private void CheckFrameAllocations()
    {
        long currentAllocations = GC.GetTotalMemory(false);
        long frameAllocations = currentAllocations - lastFrameAllocations;

        if (frameAllocations > maxFrameAllocations)
        {
            Debug.LogWarning($"과도한 프레임 할당 감지: {frameAllocations / 1024}KB");

            // 필요시 강제 GC 수행
            if (Time.time - lastGCTime > 1f) // 1초에 한 번만
            {
                ForceGarbageCollection();
            }
        }

        lastFrameAllocations = currentAllocations;
    }

    /// <summary>
    /// GC 최적화
    /// </summary>
    private void OptimizeGC()
    {
        // 메모리 사용량이 높을 때만 GC 수행
        long totalMemory = GC.GetTotalMemory(false);

        if (totalMemory > 50 * 1024 * 1024) // 50MB 이상일 때
        {
            ForceGarbageCollection();
        }
    }

    /// <summary>
    /// 강제 가비지 컬렉션
    /// </summary>
    public void ForceGarbageCollection()
    {
        lastGCTime = Time.time;

        // 풀들 정리
        CleanupPools();

        // GC 수행
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Debug.Log("강제 가비지 컬렉션 수행됨");
    }

    /// <summary>
    /// 풀들 정리
    /// </summary>
    private void CleanupPools()
    {
        stringPool?.Cleanup();
        listPool?.Cleanup();
        arrayPool?.Cleanup();
    }

    /// <summary>
    /// 메모리 모니터링
    /// </summary>
    private void MonitorMemory()
    {
        if (memoryMonitor != null)
        {
            memoryMonitor.UpdateStats();

            if (memoryMonitor.IsMemoryHigh())
            {
                Debug.LogWarning($"메모리 사용량 높음: {memoryMonitor.GetCurrentMemoryMB():F1}MB");
            }
        }
    }

    /// <summary>
    /// StringBuilder 풀에서 가져오기
    /// </summary>
    public System.Text.StringBuilder GetStringBuilder()
    {
        return stringPool?.GetStringBuilder() ?? new System.Text.StringBuilder();
    }

    /// <summary>
    /// StringBuilder 풀에 반환
    /// </summary>
    public void ReturnStringBuilder(System.Text.StringBuilder sb)
    {
        stringPool?.ReturnStringBuilder(sb);
    }

    /// <summary>
    /// List<T> 풀에서 가져오기
    /// </summary>
    public List<T> GetList<T>()
    {
        return listPool?.GetList<T>() ?? new List<T>();
    }

    /// <summary>
    /// List<T> 풀에 반환
    /// </summary>
    public void ReturnList<T>(List<T> list)
    {
        listPool?.ReturnList(list);
    }

    /// <summary>
    /// 배열 풀에서 가져오기
    /// </summary>
    public T[] GetArray<T>(int size)
    {
        return arrayPool?.GetArray<T>(size) ?? new T[size];
    }

    /// <summary>
    /// 배열 풀에 반환
    /// </summary>
    public void ReturnArray<T>(T[] array)
    {
        arrayPool?.ReturnArray(array);
    }

    /// <summary>
    /// 메모리 상태 정보 가져오기
    /// </summary>
    public MemoryStats GetMemoryStats()
    {
        return memoryMonitor?.GetStats() ?? new MemoryStats();
    }

    /// <summary>
    /// 텍스처 캐시에서 가져오기
    /// </summary>
    public Texture2D GetCachedTexture(string path)
    {
        return textureCache?.GetTexture(path);
    }

    /// <summary>
    /// 텍스처를 캐시에 저장
    /// </summary>
    public void CacheTexture(string path, Texture2D texture)
    {
        textureCache?.CacheTexture(path, texture);
    }

    /// <summary>
    /// 메시 최적화
    /// </summary>
    public Mesh OptimizeMesh(Mesh originalMesh)
    {
        return meshOptimizer?.OptimizeMesh(originalMesh) ?? originalMesh;
    }

    /// <summary>
    /// 급격한 메모리 증가 감지 시 긴급 정리
    /// </summary>
    public void EmergencyCleanup()
    {
        Debug.LogWarning("긴급 메모리 정리 수행");

        // 모든 풀 정리
        CleanupPools();

        // 텍스처 캐시 정리
        textureCache?.EmergencyCleanup();

        // 강제 GC
        ForceGarbageCollection();

        // Unity의 리소스 언로드
        Resources.UnloadUnusedAssets();
    }

    /// <summary>
    /// 메모리 최적화 보고서 출력
    /// </summary>
    [ContextMenu("Log Memory Report")]
    public void LogMemoryReport()
    {
        var stats = GetMemoryStats();

        Debug.Log("=== 메모리 최적화 보고서 ===");
        Debug.Log($"현재 메모리: {stats.CurrentMemoryMB:F1}MB");
        Debug.Log($"최대 메모리: {stats.PeakMemoryMB:F1}MB");
        Debug.Log($"GC 호출 횟수: {stats.GCCount}");
        Debug.Log($"StringPool 사용률: {stringPool?.GetUsageStats() ?? "비활성화"}");
        Debug.Log($"ListPool 사용률: {listPool?.GetUsageStats() ?? "비활성화"}");
        Debug.Log($"ArrayPool 사용률: {arrayPool?.GetUsageStats() ?? "비활성화"}");
        Debug.Log($"TextureCache 사용률: {textureCache?.GetUsageStats() ?? "비활성화"}");
        Debug.Log("========================");
    }

    private void OnDestroy()
    {
        CleanupPools();
    }
}

/// <summary>
/// 문자열 풀
/// StringBuilder 객체들을 재사용합니다.
/// </summary>
public class StringPool
{
    private readonly Queue<System.Text.StringBuilder> pool = new Queue<System.Text.StringBuilder>();
    private readonly int maxPoolSize = 20;
    private int getCount = 0;
    private int returnCount = 0;

    public System.Text.StringBuilder GetStringBuilder()
    {
        getCount++;

        if (pool.Count > 0)
        {
            var sb = pool.Dequeue();
            sb.Clear();
            return sb;
        }

        return new System.Text.StringBuilder();
    }

    public void ReturnStringBuilder(System.Text.StringBuilder sb)
    {
        if (sb != null && pool.Count < maxPoolSize)
        {
            returnCount++;
            sb.Clear();
            pool.Enqueue(sb);
        }
    }

    public void Cleanup()
    {
        while (pool.Count > maxPoolSize / 2)
        {
            pool.Dequeue();
        }
    }

    public string GetUsageStats()
    {
        float reuseRate = getCount > 0 ? (returnCount / (float)getCount * 100f) : 0f;
        return $"Get: {getCount}, Return: {returnCount}, 재사용률: {reuseRate:F1}%";
    }
}

/// <summary>
/// 리스트 풀
/// List<T> 객체들을 재사용합니다.
/// </summary>
public class ListPool
{
    private readonly Dictionary<Type, Queue<object>> pools = new Dictionary<Type, Queue<object>>();
    private readonly int maxPoolSizePerType = 10;
    private int getCount = 0;
    private int returnCount = 0;

    public List<T> GetList<T>()
    {
        getCount++;
        Type type = typeof(T);

        if (pools.TryGetValue(type, out Queue<object> pool) && pool.Count > 0)
        {
            var list = (List<T>)pool.Dequeue();
            list.Clear();
            return list;
        }

        return new List<T>();
    }

    public void ReturnList<T>(List<T> list)
    {
        if (list == null) return;

        returnCount++;
        Type type = typeof(T);

        if (!pools.TryGetValue(type, out Queue<object> pool))
        {
            pool = new Queue<object>();
            pools[type] = pool;
        }

        if (pool.Count < maxPoolSizePerType)
        {
            list.Clear();
            pool.Enqueue(list);
        }
    }

    public void Cleanup()
    {
        foreach (var pool in pools.Values)
        {
            while (pool.Count > maxPoolSizePerType / 2)
            {
                pool.Dequeue();
            }
        }
    }

    public string GetUsageStats()
    {
        float reuseRate = getCount > 0 ? (returnCount / (float)getCount * 100f) : 0f;
        return $"Get: {getCount}, Return: {returnCount}, 재사용률: {reuseRate:F1}%";
    }
}

/// <summary>
/// 배열 풀
/// 고정 크기 배열들을 재사용합니다.
/// </summary>
public class ArrayPool
{
    private readonly Dictionary<ArrayKey, Queue<Array>> pools = new Dictionary<ArrayKey, Queue<Array>>();
    private readonly int maxPoolSizePerType = 5;
    private int getCount = 0;
    private int returnCount = 0;

    private struct ArrayKey
    {
        public Type elementType;
        public int size;

        public ArrayKey(Type elementType, int size)
        {
            this.elementType = elementType;
            this.size = size;
        }
    }

    public T[] GetArray<T>(int size)
    {
        getCount++;
        var key = new ArrayKey(typeof(T), size);

        if (pools.TryGetValue(key, out Queue<Array> pool) && pool.Count > 0)
        {
            return (T[])pool.Dequeue();
        }

        return new T[size];
    }

    public void ReturnArray<T>(T[] array)
    {
        if (array == null) return;

        returnCount++;
        var key = new ArrayKey(typeof(T), array.Length);

        if (!pools.TryGetValue(key, out Queue<Array> pool))
        {
            pool = new Queue<Array>();
            pools[key] = pool;
        }

        if (pool.Count < maxPoolSizePerType)
        {
            Array.Clear(array, 0, array.Length);
            pool.Enqueue(array);
        }
    }

    public void Cleanup()
    {
        foreach (var pool in pools.Values)
        {
            while (pool.Count > maxPoolSizePerType / 2)
            {
                pool.Dequeue();
            }
        }
    }

    public string GetUsageStats()
    {
        float reuseRate = getCount > 0 ? (returnCount / (float)getCount * 100f) : 0f;
        return $"Get: {getCount}, Return: {returnCount}, 재사용률: {reuseRate:F1}%";
    }
}

/// <summary>
/// 메모리 모니터
/// </summary>
public class MemoryMonitor
{
    private MemoryStats currentStats = new MemoryStats();
    private float lastUpdateTime;

    public void UpdateStats()
    {
        currentStats.CurrentMemoryMB = GC.GetTotalMemory(false) / (1024f * 1024f);
        currentStats.PeakMemoryMB = Mathf.Max(currentStats.PeakMemoryMB, currentStats.CurrentMemoryMB);
        currentStats.GCCount = GC.CollectionCount(0) + GC.CollectionCount(1) + GC.CollectionCount(2);
        lastUpdateTime = Time.time;
    }

    public bool IsMemoryHigh()
    {
        return currentStats.CurrentMemoryMB > 100f; // 100MB 이상을 높음으로 간주
    }

    public float GetCurrentMemoryMB()
    {
        return currentStats.CurrentMemoryMB;
    }

    public MemoryStats GetStats()
    {
        return currentStats;
    }
}

/// <summary>
/// 메모리 통계 정보
/// </summary>
public struct MemoryStats
{
    public float CurrentMemoryMB;
    public float PeakMemoryMB;
    public int GCCount;
}

/// <summary>
/// 텍스처 캐시
/// 자주 사용되는 텍스처들을 메모리에 캐시합니다.
/// </summary>
public class TextureCache
{
    private readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    private readonly int maxCacheSize;
    private readonly Queue<string> accessOrder = new Queue<string>();

    public TextureCache(int maxSize)
    {
        maxCacheSize = maxSize;
    }

    public Texture2D GetTexture(string path)
    {
        if (cache.TryGetValue(path, out Texture2D texture))
        {
            // LRU 갱신
            accessOrder.Enqueue(path);
            return texture;
        }
        return null;
    }

    public void CacheTexture(string path, Texture2D texture)
    {
        if (texture == null || cache.ContainsKey(path)) return;

        // 캐시 크기 제한
        while (cache.Count >= maxCacheSize)
        {
            RemoveOldest();
        }

        cache[path] = texture;
        accessOrder.Enqueue(path);
    }

    private void RemoveOldest()
    {
        if (accessOrder.Count > 0)
        {
            string oldestPath = accessOrder.Dequeue();
            if (cache.ContainsKey(oldestPath))
            {
                cache.Remove(oldestPath);
            }
        }
    }

    public void EmergencyCleanup()
    {
        // 캐시 크기를 절반으로 줄임
        int targetSize = maxCacheSize / 2;
        while (cache.Count > targetSize)
        {
            RemoveOldest();
        }
    }

    public string GetUsageStats()
    {
        return $"캐시 크기: {cache.Count}/{maxCacheSize}";
    }
}

/// <summary>
/// 메시 최적화기
/// 메시의 버텍스와 트라이앵글을 최적화합니다.
/// </summary>
public class MeshOptimizer
{
    public Mesh OptimizeMesh(Mesh originalMesh)
    {
        if (originalMesh == null) return null;

        // 새로운 메시 생성
        Mesh optimizedMesh = new Mesh();
        optimizedMesh.name = originalMesh.name + "_Optimized";

        // 버텍스 데이터 복사
        optimizedMesh.vertices = originalMesh.vertices;
        optimizedMesh.triangles = originalMesh.triangles;
        optimizedMesh.normals = originalMesh.normals;
        optimizedMesh.uv = originalMesh.uv;

        // 바운딩 박스 재계산
        optimizedMesh.RecalculateBounds();

        // 접선 재계산 (필요한 경우)
        if (originalMesh.tangents.Length > 0)
        {
            optimizedMesh.RecalculateTangents();
        }

        // 메시 최적화
        optimizedMesh.Optimize();

        return optimizedMesh;
    }
}