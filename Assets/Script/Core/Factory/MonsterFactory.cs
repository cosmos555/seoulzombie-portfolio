using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 몬스터 팩토리
/// 몬스터 생성과 설정을 담당합니다.
/// </summary>
public class MonsterFactory : MonoBehaviour, IFactory<Monster, int>
{
    [Header("몬스터 프리팹")]
    public Monster[] monsterPrefabs;

    [Header("풀링 설정")]
    public int poolSize = 50;
    public Transform poolParent;

    // 몬스터 풀
    private Dictionary<int, Queue<Monster>> monsterPools = new Dictionary<int, Queue<Monster>>();
    private Dictionary<int, Monster> monsterPrefabMap = new Dictionary<int, Monster>();

    // 생성된 몬스터 추적
    private List<Monster> activeMonsters = new List<Monster>();

    private void Awake()
    {
        InitializeFactory();
    }

    /// <summary>
    /// 팩토리 초기화
    /// </summary>
    private void InitializeFactory()
    {
        if (poolParent == null)
        {
            poolParent = new GameObject("MonsterPool").transform;
            poolParent.SetParent(transform);
        }

        // 몬스터 프리팹 맵핑
        foreach (var prefab in monsterPrefabs)
        {
            if (prefab != null)
            {
                int monsterId = GetMonsterIdFromPrefab(prefab);
                monsterPrefabMap[monsterId] = prefab;

                // 풀 초기화
                InitializeMonsterPool(monsterId, prefab);
            }
        }
    }

    /// <summary>
    /// 몬스터 생성
    /// </summary>
    public Monster Create(int monsterId)
    {
        if (!monsterPrefabMap.ContainsKey(monsterId))
        {
            Debug.LogError($"몬스터 ID {monsterId}에 해당하는 프리팹을 찾을 수 없습니다.");
            return null;
        }

        Monster monster = GetFromPool(monsterId);
        if (monster == null)
        {
            // 풀이 비어있으면 새로 생성
            monster = CreateNewMonster(monsterId);
        }

        // 몬스터 초기화
        InitializeMonster(monster, monsterId);
        activeMonsters.Add(monster);

        return monster;
    }

    /// <summary>
    /// 특정 위치에 몬스터 생성
    /// </summary>
    public Monster CreateAt(int monsterId, Vector3 position)
    {
        Monster monster = Create(monsterId);
        if (monster != null)
        {
            monster.transform.position = position;
        }
        return monster;
    }

    /// <summary>
    /// 특정 위치와 회전으로 몬스터 생성
    /// </summary>
    public Monster CreateAt(int monsterId, Vector3 position, Quaternion rotation)
    {
        Monster monster = CreateAt(monsterId, position);
        if (monster != null)
        {
            monster.transform.rotation = rotation;
        }
        return monster;
    }

    /// <summary>
    /// 몬스터를 풀로 반환
    /// </summary>
    public void ReturnToPool(Monster monster)
    {
        if (monster == null) return;

        // 활성 몬스터 목록에서 제거
        activeMonsters.Remove(monster);

        // 몬스터 비활성화 및 정리
        monster.gameObject.SetActive(false);
        monster.transform.SetParent(poolParent);

        // 풀로 반환
        int monsterId = GetMonsterIdFromInstance(monster);
        if (monsterPools.ContainsKey(monsterId))
        {
            monsterPools[monsterId].Enqueue(monster);
        }
        else
        {
            // 풀이 없으면 파괴
            Destroy(monster.gameObject);
        }
    }

    /// <summary>
    /// 모든 활성 몬스터 제거
    /// </summary>
    public void ClearAllMonsters()
    {
        // 활성 몬스터들을 풀로 반환
        var monstersToReturn = new List<Monster>(activeMonsters);
        foreach (var monster in monstersToReturn)
        {
            ReturnToPool(monster);
        }

        activeMonsters.Clear();
    }

    /// <summary>
    /// 특정 타입의 모든 몬스터 제거
    /// </summary>
    public void ClearMonsterType(int monsterId)
    {
        var monstersToReturn = new List<Monster>();

        foreach (var monster in activeMonsters)
        {
            if (GetMonsterIdFromInstance(monster) == monsterId)
            {
                monstersToReturn.Add(monster);
            }
        }

        foreach (var monster in monstersToReturn)
        {
            ReturnToPool(monster);
        }
    }

    /// <summary>
    /// 몬스터 풀 초기화
    /// </summary>
    private void InitializeMonsterPool(int monsterId, Monster prefab)
    {
        if (!monsterPools.ContainsKey(monsterId))
        {
            monsterPools[monsterId] = new Queue<Monster>();
        }

        // 미리 몬스터들을 생성해서 풀에 추가
        for (int i = 0; i < poolSize; i++)
        {
            Monster monster = Instantiate(prefab, poolParent);
            monster.gameObject.SetActive(false);
            monsterPools[monsterId].Enqueue(monster);
        }
    }

    /// <summary>
    /// 풀에서 몬스터 가져오기
    /// </summary>
    private Monster GetFromPool(int monsterId)
    {
        if (monsterPools.ContainsKey(monsterId) && monsterPools[monsterId].Count > 0)
        {
            return monsterPools[monsterId].Dequeue();
        }
        return null;
    }

    /// <summary>
    /// 새 몬스터 생성
    /// </summary>
    private Monster CreateNewMonster(int monsterId)
    {
        Monster prefab = monsterPrefabMap[monsterId];
        Monster monster = Instantiate(prefab);
        return monster;
    }

    /// <summary>
    /// 몬스터 초기화
    /// </summary>
    private void InitializeMonster(Monster monster, int monsterId)
    {
        monster.gameObject.SetActive(true);
        monster.transform.SetParent(null);

        // 몬스터 스탯 초기화
        // 데이터베이스에서 몬스터 정보 로드 예정
        ResetMonsterStats(monster, monsterId);
    }

    /// <summary>
    /// 몬스터 스탯 리셋
    /// </summary>
    private void ResetMonsterStats(Monster monster, int monsterId)
    {
        // 체력과 기본 스탯을 초기값으로 복구
        monster.hp = monster.maxHp;
        monster.mp = monster.maxMp;

        // 상태 이상 제거
        // 상태 효과 시스템 구현 후 추가 예정
    }

    /// <summary>
    /// 프리팹에서 몬스터 ID 추출
    /// </summary>
    private int GetMonsterIdFromPrefab(Monster prefab)
    {
        // 몬스터 프리팹에서 ID를 가져오는 로직 구현 예정
        // 임시로 프리팹 이름에서 추출
        return prefab.GetInstanceID();
    }

    /// <summary>
    /// 몬스터 인스턴스에서 ID 추출
    /// </summary>
    private int GetMonsterIdFromInstance(Monster monster)
    {
        // 몬스터 인스턴스에서 ID를 가져오는 로직 구현 예정
        return monster.GetInstanceID();
    }

    /// <summary>
    /// 현재 활성 몬스터 수
    /// </summary>
    public int GetActiveMonsterCount()
    {
        return activeMonsters.Count;
    }

    /// <summary>
    /// 특정 타입의 활성 몬스터 수
    /// </summary>
    public int GetActiveMonsterCount(int monsterId)
    {
        int count = 0;
        foreach (var monster in activeMonsters)
        {
            if (GetMonsterIdFromInstance(monster) == monsterId)
            {
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// 활성 몬스터 목록 반환
    /// </summary>
    public List<Monster> GetActiveMonsters()
    {
        return new List<Monster>(activeMonsters);
    }
}