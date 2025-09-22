using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 투사체 팩토리
/// 총알, 화살, 마법 등의 투사체 생성과 관리를 담당합니다.
/// </summary>
public class ProjectileFactory : MonoBehaviour, IFactory<Projectile, int>
{
    [Header("투사체 프리팹")]
    public Projectile[] projectilePrefabs;

    [Header("풀링 설정")]
    public int poolSizePerType = 30;
    public Transform poolParent;

    // 투사체 풀
    private Dictionary<int, Queue<Projectile>> projectilePools = new Dictionary<int, Queue<Projectile>>();
    private Dictionary<int, Projectile> projectilePrefabMap = new Dictionary<int, Projectile>();

    // 활성 투사체 추적
    private List<Projectile> activeProjectiles = new List<Projectile>();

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
            poolParent = new GameObject("ProjectilePool").transform;
            poolParent.SetParent(transform);
        }

        // 투사체 프리팹 맵핑 및 풀 초기화
        foreach (var prefab in projectilePrefabs)
        {
            if (prefab != null)
            {
                int projectileId = GetProjectileIdFromPrefab(prefab);
                projectilePrefabMap[projectileId] = prefab;
                InitializeProjectilePool(projectileId, prefab);
            }
        }
    }

    /// <summary>
    /// 투사체 생성
    /// </summary>
    public Projectile Create(int projectileId)
    {
        if (!projectilePrefabMap.ContainsKey(projectileId))
        {
            Debug.LogError($"투사체 ID {projectileId}에 해당하는 프리팹을 찾을 수 없습니다.");
            return null;
        }

        Projectile projectile = GetFromPool(projectileId);
        if (projectile == null)
        {
            projectile = CreateNewProjectile(projectileId);
        }

        InitializeProjectile(projectile, projectileId);
        activeProjectiles.Add(projectile);

        return projectile;
    }

    /// <summary>
    /// 특정 위치와 방향으로 투사체 생성
    /// </summary>
    public Projectile CreateProjectile(int projectileId, Vector3 position, Vector3 direction, float speed = 10f)
    {
        Projectile projectile = Create(projectileId);
        if (projectile != null)
        {
            projectile.transform.position = position;
            projectile.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);

            // 투사체 발사
            LaunchProjectile(projectile, direction, speed);
        }
        return projectile;
    }

    /// <summary>
    /// 플레이어가 발사하는 투사체 생성
    /// </summary>
    public Projectile CreatePlayerProjectile(int projectileId, Vector3 position, Vector3 direction,
                                            float damage, float speed = 10f)
    {
        Projectile projectile = CreateProjectile(projectileId, position, direction, speed);
        if (projectile != null)
        {
            // 플레이어 투사체 설정
            SetProjectileProperties(projectile, damage, "Player");
        }
        return projectile;
    }

    /// <summary>
    /// 몬스터가 발사하는 투사체 생성
    /// </summary>
    public Projectile CreateMonsterProjectile(int projectileId, Vector3 position, Vector3 direction,
                                             float damage, float speed = 8f)
    {
        Projectile projectile = CreateProjectile(projectileId, position, direction, speed);
        if (projectile != null)
        {
            // 몬스터 투사체 설정
            SetProjectileProperties(projectile, damage, "Monster");
        }
        return projectile;
    }

    /// <summary>
    /// 투사체를 풀로 반환
    /// </summary>
    public void ReturnToPool(Projectile projectile)
    {
        if (projectile == null) return;

        // 활성 투사체 목록에서 제거
        activeProjectiles.Remove(projectile);

        // 투사체 정리 및 비활성화
        ResetProjectile(projectile);
        projectile.gameObject.SetActive(false);
        projectile.transform.SetParent(poolParent);

        // 풀로 반환
        int projectileId = GetProjectileIdFromInstance(projectile);
        if (projectilePools.ContainsKey(projectileId))
        {
            projectilePools[projectileId].Enqueue(projectile);
        }
        else
        {
            Destroy(projectile.gameObject);
        }
    }

    /// <summary>
    /// 모든 활성 투사체 제거
    /// </summary>
    public void ClearAllProjectiles()
    {
        var projectilesToReturn = new List<Projectile>(activeProjectiles);
        foreach (var projectile in projectilesToReturn)
        {
            ReturnToPool(projectile);
        }
        activeProjectiles.Clear();
    }

    /// <summary>
    /// 투사체 풀 초기화
    /// </summary>
    private void InitializeProjectilePool(int projectileId, Projectile prefab)
    {
        if (!projectilePools.ContainsKey(projectileId))
        {
            projectilePools[projectileId] = new Queue<Projectile>();
        }

        // 미리 투사체들을 생성해서 풀에 추가
        for (int i = 0; i < poolSizePerType; i++)
        {
            Projectile projectile = Instantiate(prefab, poolParent);
            projectile.gameObject.SetActive(false);
            projectilePools[projectileId].Enqueue(projectile);
        }
    }

    /// <summary>
    /// 풀에서 투사체 가져오기
    /// </summary>
    private Projectile GetFromPool(int projectileId)
    {
        if (projectilePools.ContainsKey(projectileId) && projectilePools[projectileId].Count > 0)
        {
            return projectilePools[projectileId].Dequeue();
        }
        return null;
    }

    /// <summary>
    /// 새 투사체 생성
    /// </summary>
    private Projectile CreateNewProjectile(int projectileId)
    {
        Projectile prefab = projectilePrefabMap[projectileId];
        return Instantiate(prefab);
    }

    /// <summary>
    /// 투사체 초기화
    /// </summary>
    private void InitializeProjectile(Projectile projectile, int projectileId)
    {
        projectile.gameObject.SetActive(true);
        projectile.transform.SetParent(null);
        ResetProjectile(projectile);
    }

    /// <summary>
    /// 투사체 상태 리셋
    /// </summary>
    private void ResetProjectile(Projectile projectile)
    {
        // 투사체 상태 초기화
        var rigidbody = projectile.GetComponent<Rigidbody2D>();
        if (rigidbody != null)
        {
            rigidbody.velocity = Vector2.zero;
            rigidbody.angularVelocity = 0f;
        }

        // 투사체 수명 리셋
        // 투사체 컴포넌트에 수명 시스템 구현 후 추가 예정
    }

    /// <summary>
    /// 투사체 발사
    /// </summary>
    private void LaunchProjectile(Projectile projectile, Vector3 direction, float speed)
    {
        var rigidbody = projectile.GetComponent<Rigidbody2D>();
        if (rigidbody != null)
        {
            rigidbody.velocity = direction.normalized * speed;
        }

        // 자동 제거를 위한 타이머 설정
        StartCoroutine(AutoReturnProjectile(projectile, 5f)); // 5초 후 자동 반환
    }

    /// <summary>
    /// 투사체 속성 설정
    /// </summary>
    private void SetProjectileProperties(Projectile projectile, float damage, string ownerTag)
    {
        // 투사체 컴포넌트에 데미지와 소유자 설정 추가 예정
        projectile.tag = ownerTag + "Projectile";
    }

    /// <summary>
    /// 투사체 자동 반환
    /// </summary>
    private System.Collections.IEnumerator AutoReturnProjectile(Projectile projectile, float lifetime)
    {
        yield return new WaitForSeconds(lifetime);

        if (projectile != null && projectile.gameObject.activeInHierarchy)
        {
            ReturnToPool(projectile);
        }
    }

    /// <summary>
    /// 프리팹에서 투사체 ID 추출
    /// </summary>
    private int GetProjectileIdFromPrefab(Projectile prefab)
    {
        // 투사체 프리팹에서 ID를 가져오는 로직 구현 예정
        return prefab.name.GetHashCode();
    }

    /// <summary>
    /// 투사체 인스턴스에서 ID 추출
    /// </summary>
    private int GetProjectileIdFromInstance(Projectile projectile)
    {
        // 투사체 인스턴스에서 ID를 가져오는 로직 구현 예정
        return projectile.name.GetHashCode();
    }

    /// <summary>
    /// 현재 활성 투사체 수
    /// </summary>
    public int GetActiveProjectileCount()
    {
        return activeProjectiles.Count;
    }

    /// <summary>
    /// 활성 투사체 목록 반환
    /// </summary>
    public List<Projectile> GetActiveProjectiles()
    {
        return new List<Projectile>(activeProjectiles);
    }
}