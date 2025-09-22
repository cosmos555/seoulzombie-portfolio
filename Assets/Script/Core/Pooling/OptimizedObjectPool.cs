using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 최적화된 오브젝트 풀
/// 메모리 할당을 최소화하고 성능을 향상시킨 오브젝트 풀링 시스템
/// </summary>
public class OptimizedObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform poolParent;
    private readonly Queue<T> availableObjects;
    private readonly HashSet<T> activeObjects;
    private readonly int maxPoolSize;
    private readonly bool autoExpand;

    // 성능 최적화를 위한 캐시
    private readonly ComponentCache<T> componentCache;

    /// <summary>
    /// 생성자
    /// </summary>
    public OptimizedObjectPool(T prefab, Transform poolParent, int initialSize = 10, int maxSize = 100, bool autoExpand = true)
    {
        this.prefab = prefab;
        this.poolParent = poolParent;
        this.maxPoolSize = maxSize;
        this.autoExpand = autoExpand;

        availableObjects = new Queue<T>(initialSize);
        activeObjects = new HashSet<T>();
        componentCache = new ComponentCache<T>();

        // 초기 풀 생성
        PrewarmPool(initialSize);
    }

    /// <summary>
    /// 풀 사전 워밍 (초기 객체 생성)
    /// </summary>
    private void PrewarmPool(int count)
    {
        for (int i = 0; i < count; i++)
        {
            T newObject = CreateNewObject();
            newObject.gameObject.SetActive(false);
            availableObjects.Enqueue(newObject);
        }
    }

    /// <summary>
    /// 새 객체 생성
    /// </summary>
    private T CreateNewObject()
    {
        T newObject = Object.Instantiate(prefab, poolParent);
        componentCache.CacheComponents(newObject);
        return newObject;
    }

    /// <summary>
    /// 풀에서 객체 가져오기
    /// </summary>
    public T Get()
    {
        T pooledObject;

        if (availableObjects.Count > 0)
        {
            pooledObject = availableObjects.Dequeue();
        }
        else if (autoExpand && GetTotalObjectCount() < maxPoolSize)
        {
            pooledObject = CreateNewObject();
        }
        else
        {
            Debug.LogWarning($"오브젝트 풀이 고갈되었습니다. 타입: {typeof(T).Name}");
            return null;
        }

        // 객체 활성화 및 초기화
        pooledObject.gameObject.SetActive(true);
        activeObjects.Add(pooledObject);

        // 풀링된 객체라면 초기화
        if (pooledObject is IPoolable poolable)
        {
            poolable.OnObjectSpawn();
        }

        return pooledObject;
    }

    /// <summary>
    /// 특정 위치에서 객체 가져오기
    /// </summary>
    public T Get(Vector3 position)
    {
        T obj = Get();
        if (obj != null)
        {
            obj.transform.position = position;
        }
        return obj;
    }

    /// <summary>
    /// 특정 위치와 회전으로 객체 가져오기
    /// </summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = Get(position);
        if (obj != null)
        {
            obj.transform.rotation = rotation;
        }
        return obj;
    }

    /// <summary>
    /// 객체를 풀로 반환
    /// </summary>
    public void Return(T pooledObject)
    {
        if (pooledObject == null || !activeObjects.Contains(pooledObject))
        {
            return;
        }

        // 풀링된 객체라면 정리
        if (pooledObject is IPoolable poolable)
        {
            poolable.OnObjectDespawn();
        }

        // 객체 비활성화 및 부모 설정
        pooledObject.gameObject.SetActive(false);
        pooledObject.transform.SetParent(poolParent);
        pooledObject.transform.localPosition = Vector3.zero;
        pooledObject.transform.localRotation = Quaternion.identity;

        // 풀 상태 업데이트
        activeObjects.Remove(pooledObject);
        availableObjects.Enqueue(pooledObject);
    }

    /// <summary>
    /// 모든 활성 객체를 풀로 반환
    /// </summary>
    public void ReturnAll()
    {
        var objectsToReturn = new List<T>(activeObjects);
        foreach (var obj in objectsToReturn)
        {
            Return(obj);
        }
    }

    /// <summary>
    /// 풀의 모든 객체 제거
    /// </summary>
    public void Clear()
    {
        ReturnAll();

        while (availableObjects.Count > 0)
        {
            T obj = availableObjects.Dequeue();
            if (obj != null)
            {
                Object.Destroy(obj.gameObject);
            }
        }

        availableObjects.Clear();
        activeObjects.Clear();
        componentCache.Clear();
    }

    /// <summary>
    /// 풀 크기 조정
    /// </summary>
    public void Resize(int newSize)
    {
        newSize = Mathf.Clamp(newSize, 1, maxPoolSize);

        while (availableObjects.Count > newSize)
        {
            T obj = availableObjects.Dequeue();
            if (obj != null)
            {
                Object.Destroy(obj.gameObject);
            }
        }

        while (availableObjects.Count < newSize)
        {
            T newObject = CreateNewObject();
            newObject.gameObject.SetActive(false);
            availableObjects.Enqueue(newObject);
        }
    }

    /// <summary>
    /// 풀 상태 정보
    /// </summary>
    public PoolStats GetStats()
    {
        return new PoolStats
        {
            ActiveCount = activeObjects.Count,
            AvailableCount = availableObjects.Count,
            TotalCount = GetTotalObjectCount(),
            MaxSize = maxPoolSize
        };
    }

    /// <summary>
    /// 전체 객체 수
    /// </summary>
    private int GetTotalObjectCount()
    {
        return activeObjects.Count + availableObjects.Count;
    }

    /// <summary>
    /// 컴포넌트 캐시에서 컴포넌트 가져오기
    /// </summary>
    public TComponent GetCachedComponent<TComponent>(T obj) where TComponent : Component
    {
        return componentCache.GetComponent<TComponent>(obj);
    }
}

/// <summary>
/// 풀링 가능한 객체 인터페이스
/// </summary>
public interface IPoolable
{
    /// <summary>
    /// 풀에서 나올 때 호출
    /// </summary>
    void OnObjectSpawn();

    /// <summary>
    /// 풀로 돌아갈 때 호출
    /// </summary>
    void OnObjectDespawn();
}

/// <summary>
/// 풀 상태 정보
/// </summary>
public struct PoolStats
{
    public int ActiveCount;
    public int AvailableCount;
    public int TotalCount;
    public int MaxSize;

    public float UsageRatio => MaxSize > 0 ? (float)ActiveCount / MaxSize : 0f;
    public bool IsNearCapacity => UsageRatio > 0.8f;
}

/// <summary>
/// 컴포넌트 캐시 (성능 최적화용)
/// </summary>
public class ComponentCache<T> where T : Component
{
    private readonly Dictionary<T, Dictionary<Type, Component>> cache = new Dictionary<T, Dictionary<Type, Component>>();

    public void CacheComponents(T obj)
    {
        if (!cache.ContainsKey(obj))
        {
            cache[obj] = new Dictionary<Type, Component>();
        }
    }

    public TComponent GetComponent<TComponent>(T obj) where TComponent : Component
    {
        if (!cache.ContainsKey(obj))
        {
            CacheComponents(obj);
        }

        Type componentType = typeof(TComponent);
        var objCache = cache[obj];

        if (!objCache.ContainsKey(componentType))
        {
            TComponent component = obj.GetComponent<TComponent>();
            objCache[componentType] = component;
            return component;
        }

        return objCache[componentType] as TComponent;
    }

    public void Clear()
    {
        cache.Clear();
    }
}