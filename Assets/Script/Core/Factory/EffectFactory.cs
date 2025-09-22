using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 이펙트 팩토리
/// 파티클 이펙트, UI 이펙트 등의 생성과 관리를 담당합니다.
/// </summary>
public class EffectFactory : MonoBehaviour
{
    [Header("이펙트 프리팹")]
    public GameObject[] effectPrefabs;

    [Header("풀링 설정")]
    public int poolSizePerEffect = 20;
    public Transform poolParent;

    [Header("자동 제거 설정")]
    public float defaultLifetime = 3f;

    // 이펙트 풀
    private Dictionary<string, Queue<GameObject>> effectPools = new Dictionary<string, Queue<GameObject>>();
    private Dictionary<string, GameObject> effectPrefabMap = new Dictionary<string, GameObject>();

    // 활성 이펙트 추적
    private List<GameObject> activeEffects = new List<GameObject>();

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
            poolParent = new GameObject("EffectPool").transform;
            poolParent.SetParent(transform);
        }

        // 이펙트 프리팹 맵핑 및 풀 초기화
        foreach (var prefab in effectPrefabs)
        {
            if (prefab != null)
            {
                string effectName = prefab.name;
                effectPrefabMap[effectName] = prefab;
                InitializeEffectPool(effectName, prefab);
            }
        }
    }

    /// <summary>
    /// 이펙트 생성 (이름으로)
    /// </summary>
    public GameObject CreateEffect(string effectName)
    {
        if (!effectPrefabMap.ContainsKey(effectName))
        {
            Debug.LogError($"이펙트 '{effectName}'을 찾을 수 없습니다.");
            return null;
        }

        GameObject effect = GetFromPool(effectName);
        if (effect == null)
        {
            effect = CreateNewEffect(effectName);
        }

        InitializeEffect(effect);
        activeEffects.Add(effect);

        return effect;
    }

    /// <summary>
    /// 특정 위치에 이펙트 생성
    /// </summary>
    public GameObject CreateEffectAt(string effectName, Vector3 position)
    {
        GameObject effect = CreateEffect(effectName);
        if (effect != null)
        {
            effect.transform.position = position;
        }
        return effect;
    }

    /// <summary>
    /// 특정 위치와 회전으로 이펙트 생성
    /// </summary>
    public GameObject CreateEffectAt(string effectName, Vector3 position, Quaternion rotation)
    {
        GameObject effect = CreateEffectAt(effectName, position);
        if (effect != null)
        {
            effect.transform.rotation = rotation;
        }
        return effect;
    }

    /// <summary>
    /// 오브젝트에 붙여서 이펙트 생성
    /// </summary>
    public GameObject CreateEffectOn(string effectName, Transform parent, Vector3 localPosition = default)
    {
        GameObject effect = CreateEffect(effectName);
        if (effect != null)
        {
            effect.transform.SetParent(parent);
            effect.transform.localPosition = localPosition;
        }
        return effect;
    }

    /// <summary>
    /// 자동 제거되는 이펙트 생성
    /// </summary>
    public GameObject CreateTemporaryEffect(string effectName, Vector3 position, float lifetime = -1f)
    {
        GameObject effect = CreateEffectAt(effectName, position);
        if (effect != null)
        {
            float actualLifetime = lifetime > 0 ? lifetime : defaultLifetime;
            StartCoroutine(AutoReturnEffect(effect, actualLifetime));
        }
        return effect;
    }

    /// <summary>
    /// 히트 이펙트 생성 (타격 시)
    /// </summary>
    public GameObject CreateHitEffect(Vector3 position, float damage)
    {
        string effectName = GetHitEffectName(damage);
        return CreateTemporaryEffect(effectName, position, 1f);
    }

    /// <summary>
    /// 크리티컬 히트 이펙트 생성
    /// </summary>
    public GameObject CreateCriticalHitEffect(Vector3 position)
    {
        return CreateTemporaryEffect("CriticalHit", position, 1.5f);
    }

    /// <summary>
    /// 레벨업 이펙트 생성
    /// </summary>
    public GameObject CreateLevelUpEffect(Transform target)
    {
        return CreateEffectOn("LevelUp", target);
    }

    /// <summary>
    /// 스킬 이펙트 생성
    /// </summary>
    public GameObject CreateSkillEffect(string skillName, Vector3 position)
    {
        string effectName = $"Skill_{skillName}";
        return CreateTemporaryEffect(effectName, position, 2f);
    }

    /// <summary>
    /// 이펙트를 풀로 반환
    /// </summary>
    public void ReturnToPool(GameObject effect)
    {
        if (effect == null) return;

        // 활성 이펙트 목록에서 제거
        activeEffects.Remove(effect);

        // 이펙트 정리 및 비활성화
        ResetEffect(effect);
        effect.SetActive(false);
        effect.transform.SetParent(poolParent);

        // 풀로 반환
        string effectName = GetEffectNameFromInstance(effect);
        if (effectPools.ContainsKey(effectName))
        {
            effectPools[effectName].Enqueue(effect);
        }
        else
        {
            Destroy(effect);
        }
    }

    /// <summary>
    /// 모든 활성 이펙트 제거
    /// </summary>
    public void ClearAllEffects()
    {
        var effectsToReturn = new List<GameObject>(activeEffects);
        foreach (var effect in effectsToReturn)
        {
            ReturnToPool(effect);
        }
        activeEffects.Clear();
    }

    /// <summary>
    /// 이펙트 풀 초기화
    /// </summary>
    private void InitializeEffectPool(string effectName, GameObject prefab)
    {
        if (!effectPools.ContainsKey(effectName))
        {
            effectPools[effectName] = new Queue<GameObject>();
        }

        // 미리 이펙트들을 생성해서 풀에 추가
        for (int i = 0; i < poolSizePerEffect; i++)
        {
            GameObject effect = Instantiate(prefab, poolParent);
            effect.SetActive(false);
            effectPools[effectName].Enqueue(effect);
        }
    }

    /// <summary>
    /// 풀에서 이펙트 가져오기
    /// </summary>
    private GameObject GetFromPool(string effectName)
    {
        if (effectPools.ContainsKey(effectName) && effectPools[effectName].Count > 0)
        {
            return effectPools[effectName].Dequeue();
        }
        return null;
    }

    /// <summary>
    /// 새 이펙트 생성
    /// </summary>
    private GameObject CreateNewEffect(string effectName)
    {
        GameObject prefab = effectPrefabMap[effectName];
        return Instantiate(prefab);
    }

    /// <summary>
    /// 이펙트 초기화
    /// </summary>
    private void InitializeEffect(GameObject effect)
    {
        effect.SetActive(true);
        effect.transform.SetParent(null);
        ResetEffect(effect);
    }

    /// <summary>
    /// 이펙트 상태 리셋
    /// </summary>
    private void ResetEffect(GameObject effect)
    {
        // 파티클 시스템 리셋
        var particleSystems = effect.GetComponentsInChildren<ParticleSystem>();
        foreach (var ps in particleSystems)
        {
            ps.Stop();
            ps.Clear();
            ps.Play();
        }

        // 애니메이터 리셋
        var animator = effect.GetComponent<Animator>();
        if (animator != null)
        {
            animator.Play("Default", 0, 0f);
        }
    }

    /// <summary>
    /// 이펙트 자동 반환
    /// </summary>
    private System.Collections.IEnumerator AutoReturnEffect(GameObject effect, float lifetime)
    {
        yield return new WaitForSeconds(lifetime);

        if (effect != null && effect.activeInHierarchy)
        {
            ReturnToPool(effect);
        }
    }

    /// <summary>
    /// 데미지에 따른 히트 이펙트 이름 결정
    /// </summary>
    private string GetHitEffectName(float damage)
    {
        if (damage >= 100)
            return "HitEffect_Heavy";
        else if (damage >= 50)
            return "HitEffect_Medium";
        else
            return "HitEffect_Light";
    }

    /// <summary>
    /// 이펙트 인스턴스에서 이름 추출
    /// </summary>
    private string GetEffectNameFromInstance(GameObject effect)
    {
        // 인스턴스 이름에서 "(Clone)" 제거
        return effect.name.Replace("(Clone)", "").Trim();
    }

    /// <summary>
    /// 현재 활성 이펙트 수
    /// </summary>
    public int GetActiveEffectCount()
    {
        return activeEffects.Count;
    }

    /// <summary>
    /// 활성 이펙트 목록 반환
    /// </summary>
    public List<GameObject> GetActiveEffects()
    {
        return new List<GameObject>(activeEffects);
    }
}