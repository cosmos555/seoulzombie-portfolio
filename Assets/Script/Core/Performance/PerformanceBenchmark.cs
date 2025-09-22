using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Profiling;
using System.Text;

/// <summary>
/// 성능 벤치마크 시스템
/// 코드 성능을 측정하고 분석하는 도구입니다.
/// </summary>
public class PerformanceBenchmark : MonoBehaviour
{
    [Header("=== 벤치마크 설정 ===")]
    public bool enableBenchmark = true;
    public bool enableDetailedLogging = false;
    public int maxStoredResults = 100;

    [Header("=== 프레임레이트 모니터링 ===")]
    public bool monitorFrameRate = true;
    public float frameRateUpdateInterval = 1f;

    [Header("=== 메모리 모니터링 ===")]
    public bool monitorMemory = true;
    public float memoryUpdateInterval = 5f;

    // 싱글톤 인스턴스
    private static PerformanceBenchmark _instance;
    public static PerformanceBenchmark Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<PerformanceBenchmark>();
                if (_instance == null)
                {
                    GameObject benchmark = new GameObject("PerformanceBenchmark");
                    _instance = benchmark.AddComponent<PerformanceBenchmark>();
                    DontDestroyOnLoad(benchmark);
                }
            }
            return _instance;
        }
    }

    // 벤치마크 데이터 저장소
    private Dictionary<string, List<BenchmarkResult>> benchmarkResults = new Dictionary<string, List<BenchmarkResult>>();
    private Dictionary<string, Stopwatch> activeStopwatches = new Dictionary<string, Stopwatch>();

    // 프레임레이트 모니터링
    private FrameRateMonitor frameRateMonitor;

    // 메모리 모니터링
    private MemoryProfiler memoryProfiler;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeBenchmark();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 벤치마크 시스템 초기화
    /// </summary>
    private void InitializeBenchmark()
    {
        if (monitorFrameRate)
        {
            frameRateMonitor = new FrameRateMonitor(frameRateUpdateInterval);
        }

        if (monitorMemory)
        {
            memoryProfiler = new MemoryProfiler(memoryUpdateInterval);
        }

        UnityEngine.Debug.Log("성능 벤치마크 시스템이 초기화되었습니다.");
    }

    private void Update()
    {
        if (!enableBenchmark) return;

        frameRateMonitor?.Update();
        memoryProfiler?.Update();
    }

    /// <summary>
    /// 벤치마크 시작
    /// </summary>
    public void StartBenchmark(string testName)
    {
        if (!enableBenchmark) return;

        if (activeStopwatches.ContainsKey(testName))
        {
            UnityEngine.Debug.LogWarning($"벤치마크 '{testName}'이 이미 실행 중입니다.");
            return;
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        activeStopwatches[testName] = stopwatch;

        if (enableDetailedLogging)
        {
            UnityEngine.Debug.Log($"벤치마크 시작: {testName}");
        }
    }

    /// <summary>
    /// 벤치마크 종료
    /// </summary>
    public BenchmarkResult EndBenchmark(string testName)
    {
        if (!enableBenchmark)
        {
            return new BenchmarkResult { TestName = testName, ElapsedMilliseconds = 0 };
        }

        if (!activeStopwatches.TryGetValue(testName, out Stopwatch stopwatch))
        {
            UnityEngine.Debug.LogError($"벤치마크 '{testName}'을 찾을 수 없습니다.");
            return new BenchmarkResult { TestName = testName, ElapsedMilliseconds = 0 };
        }

        stopwatch.Stop();
        activeStopwatches.Remove(testName);

        var result = new BenchmarkResult
        {
            TestName = testName,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
            ElapsedTicks = stopwatch.ElapsedTicks,
            Timestamp = DateTime.Now,
            MemoryBefore = GetCurrentMemoryMB(),
            MemoryAfter = GetCurrentMemoryMB()
        };

        StoreBenchmarkResult(result);

        if (enableDetailedLogging)
        {
            UnityEngine.Debug.Log($"벤치마크 완료: {testName} - {result.ElapsedMilliseconds}ms");
        }

        return result;
    }

    /// <summary>
    /// 함수 실행 시간 측정
    /// </summary>
    public BenchmarkResult MeasureExecution(string testName, Action action)
    {
        if (!enableBenchmark)
        {
            action?.Invoke();
            return new BenchmarkResult { TestName = testName, ElapsedMilliseconds = 0 };
        }

        float memoryBefore = GetCurrentMemoryMB();

        var stopwatch = Stopwatch.StartNew();
        action?.Invoke();
        stopwatch.Stop();

        float memoryAfter = GetCurrentMemoryMB();

        var result = new BenchmarkResult
        {
            TestName = testName,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
            ElapsedTicks = stopwatch.ElapsedTicks,
            Timestamp = DateTime.Now,
            MemoryBefore = memoryBefore,
            MemoryAfter = memoryAfter
        };

        StoreBenchmarkResult(result);

        if (enableDetailedLogging)
        {
            UnityEngine.Debug.Log($"실행 시간 측정: {testName} - {result.ElapsedMilliseconds}ms, 메모리 변화: {result.MemoryDelta:F2}MB");
        }

        return result;
    }

    /// <summary>
    /// 반복 실행 벤치마크
    /// </summary>
    public BenchmarkSummary MeasureRepeated(string testName, Action action, int iterations)
    {
        if (!enableBenchmark || iterations <= 0)
        {
            for (int i = 0; i < iterations; i++)
                action?.Invoke();

            return new BenchmarkSummary { TestName = testName, Iterations = iterations };
        }

        var results = new List<BenchmarkResult>();

        for (int i = 0; i < iterations; i++)
        {
            var result = MeasureExecution($"{testName}_iteration_{i}", action);
            results.Add(result);
        }

        var summary = CalculateSummary(testName, results);

        if (enableDetailedLogging)
        {
            UnityEngine.Debug.Log($"반복 벤치마크: {testName} - 평균: {summary.AverageMs:F2}ms, 최대: {summary.MaxMs}ms, 최소: {summary.MinMs}ms");
        }

        return summary;
    }

    /// <summary>
    /// 메모리 사용량 측정
    /// </summary>
    public MemoryBenchmarkResult MeasureMemoryUsage(string testName, Action action)
    {
        if (!enableBenchmark)
        {
            action?.Invoke();
            return new MemoryBenchmarkResult { TestName = testName };
        }

        // 가비지 컬렉션 수행 (정확한 측정을 위해)
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long memoryBefore = GC.GetTotalMemory(false);
        long managedBefore = Profiler.GetTotalAllocatedMemory(false);

        action?.Invoke();

        long memoryAfter = GC.GetTotalMemory(false);
        long managedAfter = Profiler.GetTotalAllocatedMemory(false);

        var result = new MemoryBenchmarkResult
        {
            TestName = testName,
            MemoryAllocated = memoryAfter - memoryBefore,
            ManagedMemoryAllocated = managedAfter - managedBefore,
            Timestamp = DateTime.Now
        };

        if (enableDetailedLogging)
        {
            UnityEngine.Debug.Log($"메모리 사용량: {testName} - 할당: {result.MemoryAllocated / 1024}KB, 관리: {result.ManagedMemoryAllocated / 1024}KB");
        }

        return result;
    }

    /// <summary>
    /// 벤치마크 결과 저장
    /// </summary>
    private void StoreBenchmarkResult(BenchmarkResult result)
    {
        if (!benchmarkResults.ContainsKey(result.TestName))
        {
            benchmarkResults[result.TestName] = new List<BenchmarkResult>();
        }

        var results = benchmarkResults[result.TestName];
        results.Add(result);

        // 최대 저장 개수 제한
        if (results.Count > maxStoredResults)
        {
            results.RemoveAt(0);
        }
    }

    /// <summary>
    /// 요약 통계 계산
    /// </summary>
    private BenchmarkSummary CalculateSummary(string testName, List<BenchmarkResult> results)
    {
        if (results.Count == 0)
            return new BenchmarkSummary { TestName = testName };

        long totalMs = 0;
        long minMs = long.MaxValue;
        long maxMs = long.MinValue;

        foreach (var result in results)
        {
            totalMs += result.ElapsedMilliseconds;
            minMs = Math.Min(minMs, result.ElapsedMilliseconds);
            maxMs = Math.Max(maxMs, result.ElapsedMilliseconds);
        }

        return new BenchmarkSummary
        {
            TestName = testName,
            Iterations = results.Count,
            TotalMs = totalMs,
            AverageMs = (double)totalMs / results.Count,
            MinMs = minMs,
            MaxMs = maxMs
        };
    }

    /// <summary>
    /// 현재 메모리 사용량 (MB)
    /// </summary>
    private float GetCurrentMemoryMB()
    {
        return GC.GetTotalMemory(false) / (1024f * 1024f);
    }

    /// <summary>
    /// 벤치마크 결과 가져오기
    /// </summary>
    public List<BenchmarkResult> GetBenchmarkResults(string testName)
    {
        return benchmarkResults.TryGetValue(testName, out List<BenchmarkResult> results)
            ? new List<BenchmarkResult>(results)
            : new List<BenchmarkResult>();
    }

    /// <summary>
    /// 모든 벤치마크 결과 가져오기
    /// </summary>
    public Dictionary<string, List<BenchmarkResult>> GetAllBenchmarkResults()
    {
        var allResults = new Dictionary<string, List<BenchmarkResult>>();
        foreach (var kvp in benchmarkResults)
        {
            allResults[kvp.Key] = new List<BenchmarkResult>(kvp.Value);
        }
        return allResults;
    }

    /// <summary>
    /// 프레임레이트 정보 가져오기
    /// </summary>
    public FrameRateInfo GetFrameRateInfo()
    {
        return frameRateMonitor?.GetCurrentInfo() ?? new FrameRateInfo();
    }

    /// <summary>
    /// 메모리 프로파일 정보 가져오기
    /// </summary>
    public MemoryProfileInfo GetMemoryProfileInfo()
    {
        return memoryProfiler?.GetCurrentInfo() ?? new MemoryProfileInfo();
    }

    /// <summary>
    /// 벤치마크 보고서 생성
    /// </summary>
    [ContextMenu("Generate Benchmark Report")]
    public void GenerateBenchmarkReport()
    {
        var report = new StringBuilder();
        report.AppendLine("=== 성능 벤치마크 보고서 ===");
        report.AppendLine($"생성 시간: {DateTime.Now}");
        report.AppendLine();

        // 프레임레이트 정보
        if (frameRateMonitor != null)
        {
            var frameInfo = frameRateMonitor.GetCurrentInfo();
            report.AppendLine("=== 프레임레이트 ===");
            report.AppendLine($"현재 FPS: {frameInfo.CurrentFPS:F1}");
            report.AppendLine($"평균 FPS: {frameInfo.AverageFPS:F1}");
            report.AppendLine($"최소 FPS: {frameInfo.MinFPS:F1}");
            report.AppendLine($"최대 FPS: {frameInfo.MaxFPS:F1}");
            report.AppendLine();
        }

        // 메모리 정보
        if (memoryProfiler != null)
        {
            var memoryInfo = memoryProfiler.GetCurrentInfo();
            report.AppendLine("=== 메모리 사용량 ===");
            report.AppendLine($"현재 메모리: {memoryInfo.CurrentMemoryMB:F1}MB");
            report.AppendLine($"최대 메모리: {memoryInfo.PeakMemoryMB:F1}MB");
            report.AppendLine($"GC 수집 횟수: {memoryInfo.GCCollections}");
            report.AppendLine();
        }

        // 벤치마크 결과
        report.AppendLine("=== 벤치마크 결과 ===");
        foreach (var kvp in benchmarkResults)
        {
            var summary = CalculateSummary(kvp.Key, kvp.Value);
            report.AppendLine($"테스트: {summary.TestName}");
            report.AppendLine($"  실행 횟수: {summary.Iterations}");
            report.AppendLine($"  평균 시간: {summary.AverageMs:F2}ms");
            report.AppendLine($"  최소 시간: {summary.MinMs}ms");
            report.AppendLine($"  최대 시간: {summary.MaxMs}ms");
            report.AppendLine();
        }

        UnityEngine.Debug.Log(report.ToString());
    }

    /// <summary>
    /// 벤치마크 데이터 초기화
    /// </summary>
    [ContextMenu("Clear Benchmark Data")]
    public void ClearBenchmarkData()
    {
        benchmarkResults.Clear();
        activeStopwatches.Clear();
        frameRateMonitor?.Reset();
        memoryProfiler?.Reset();

        UnityEngine.Debug.Log("벤치마크 데이터가 초기화되었습니다.");
    }

    private void OnDestroy()
    {
        benchmarkResults.Clear();
        activeStopwatches.Clear();
    }
}

// 데이터 구조체들
[Serializable]
public struct BenchmarkResult
{
    public string TestName;
    public long ElapsedMilliseconds;
    public long ElapsedTicks;
    public DateTime Timestamp;
    public float MemoryBefore;
    public float MemoryAfter;

    public float MemoryDelta => MemoryAfter - MemoryBefore;
}

[Serializable]
public struct BenchmarkSummary
{
    public string TestName;
    public int Iterations;
    public long TotalMs;
    public double AverageMs;
    public long MinMs;
    public long MaxMs;
}

[Serializable]
public struct MemoryBenchmarkResult
{
    public string TestName;
    public long MemoryAllocated;
    public long ManagedMemoryAllocated;
    public DateTime Timestamp;
}

[Serializable]
public struct FrameRateInfo
{
    public float CurrentFPS;
    public float AverageFPS;
    public float MinFPS;
    public float MaxFPS;
    public int TotalFrames;
}

[Serializable]
public struct MemoryProfileInfo
{
    public float CurrentMemoryMB;
    public float PeakMemoryMB;
    public int GCCollections;
    public long TotalAllocatedMemory;
}

/// <summary>
/// 프레임레이트 모니터
/// </summary>
public class FrameRateMonitor
{
    private float updateInterval;
    private float accumulator = 0f;
    private int frameCount = 0;
    private float lastUpdateTime = 0f;

    private FrameRateInfo currentInfo = new FrameRateInfo
    {
        MinFPS = float.MaxValue,
        MaxFPS = float.MinValue
    };

    public FrameRateMonitor(float updateInterval)
    {
        this.updateInterval = updateInterval;
        lastUpdateTime = Time.time;
    }

    public void Update()
    {
        accumulator += Time.unscaledDeltaTime;
        frameCount++;

        float currentFPS = 1f / Time.unscaledDeltaTime;
        currentInfo.CurrentFPS = currentFPS;
        currentInfo.MinFPS = Math.Min(currentInfo.MinFPS, currentFPS);
        currentInfo.MaxFPS = Math.Max(currentInfo.MaxFPS, currentFPS);
        currentInfo.TotalFrames++;

        if (Time.time - lastUpdateTime >= updateInterval)
        {
            currentInfo.AverageFPS = frameCount / accumulator;
            accumulator = 0f;
            frameCount = 0;
            lastUpdateTime = Time.time;
        }
    }

    public FrameRateInfo GetCurrentInfo()
    {
        return currentInfo;
    }

    public void Reset()
    {
        currentInfo = new FrameRateInfo
        {
            MinFPS = float.MaxValue,
            MaxFPS = float.MinValue
        };
        accumulator = 0f;
        frameCount = 0;
        lastUpdateTime = Time.time;
    }
}

/// <summary>
/// 메모리 프로파일러
/// </summary>
public class MemoryProfiler
{
    private float updateInterval;
    private float lastUpdateTime = 0f;
    private MemoryProfileInfo currentInfo;

    public MemoryProfiler(float updateInterval)
    {
        this.updateInterval = updateInterval;
        lastUpdateTime = Time.time;
        UpdateMemoryInfo();
    }

    public void Update()
    {
        if (Time.time - lastUpdateTime >= updateInterval)
        {
            UpdateMemoryInfo();
            lastUpdateTime = Time.time;
        }
    }

    private void UpdateMemoryInfo()
    {
        float currentMemory = GC.GetTotalMemory(false) / (1024f * 1024f);

        currentInfo.CurrentMemoryMB = currentMemory;
        currentInfo.PeakMemoryMB = Math.Max(currentInfo.PeakMemoryMB, currentMemory);
        currentInfo.GCCollections = GC.CollectionCount(0) + GC.CollectionCount(1) + GC.CollectionCount(2);
        currentInfo.TotalAllocatedMemory = Profiler.GetTotalAllocatedMemory(false);
    }

    public MemoryProfileInfo GetCurrentInfo()
    {
        return currentInfo;
    }

    public void Reset()
    {
        currentInfo = new MemoryProfileInfo();
        UpdateMemoryInfo();
    }
}