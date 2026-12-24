using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class LevelGenerate : MonoBehaviour
{
    [Serializable]
    public class FishSpawnEntry
    {
        public FishType type;
        [Min(0f)] public float weight = 1f;
        public float minDepth = 10f;
        public float maxDepth = 60f;
    }

    public GameObject fishPrefab;
    public Transform fishTransform;

    [Header("生成密度")]
    [Tooltip("相邻生成位置的深度间距（深度单位，1 = unitDepth 对应的世界高度）")]
    [SerializeField] private float depthInterval = 1.5f;
    [Tooltip("每个生成位置实际生成一条鱼的概率")]
    [SerializeField, Range(0f, 1f)] private float spawnProbability = 0.55f;
    [Tooltip("深度间距的随机浮动比例，避免鱼排成整齐的直线")]
    [SerializeField, Range(0f, 0.5f)] private float spacingJitter = 0.15f;

    [Header("水平范围")]
    [SerializeField] private float minSpawnX = -3f;
    [SerializeField] private float maxSpawnX = 3f;

    [Header("方向")]
    [Tooltip("生成静止鱼的概率，0 表示所有鱼都左右游动")]
    [SerializeField, Range(0f, 1f)] private float stationaryChance = 0f;

    [Header("鱼种配置")]
    [Tooltip("按权重和深度范围随机选择鱼种；越深的鱼种可以把 minDepth 调大")]
    [SerializeField] private FishSpawnEntry[] spawnEntries = Array.Empty<FishSpawnEntry>();

    private const float StartGenerateDepth = 10f;   //从该深度开始生成鱼
    private const float MinBottomMargin = 0.5f;     //底部留空，避免贴着最大深度生成

    private float maxDepth;
    private float unitDepth;
    private float startDeepPos;

    private ObjectPool<Fish> fishPrefabPool;
    private readonly List<Fish> fishList = new();

    private void Start()
    {
        GameManager gm = GameManager.Instance;
        unitDepth = gm.UnitDepth;
        maxDepth = gm.maxDepth;
        startDeepPos = gm.StartDeepPos;

        fishPrefabPool = new ObjectPool<Fish>
        (
            createFunc: () =>
            {
                var fishObj = Instantiate(fishPrefab, fishTransform);
                return fishObj.GetComponent<Fish>();
            },
            actionOnGet: (f) =>
            {
                f.gameObject.SetActive(true);
            },
            actionOnRelease: (f) =>
            {
                f.gameObject.SetActive(false);
            },
            actionOnDestroy: (f) =>
            {
                Destroy(f.gameObject);
            },
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 60
        );
    }

    public void GenerateLevel()
    {
        if (fishPrefabPool == null) return;

        //先清掉上一局残留的鱼，保证重复调用不会叠加密度
        ClearFish();

        float maxSpawnDepth = maxDepth - MinBottomMargin;
        float depth = StartGenerateDepth + Random.Range(0f, depthInterval * spacingJitter);

        while (depth <= maxSpawnDepth)
        {
            if (Random.value <= spawnProbability)
            {
                SpawnFish(depth);
            }

            //每条鱼的纵向位置间隔至少为 depthInterval * (1 - spacingJitter)
            depth += depthInterval * Random.Range(1f - spacingJitter, 1f + spacingJitter);
        }
    }

    public void ClearFish()
    {
        foreach (var fish in fishList)
        {
            if (fish != null)
            {
                fishPrefabPool.Release(fish);
            }
        }
        fishList.Clear();
    }

    private void SpawnFish(float depth)
    {
        FishType type = PickType(depth);
        int moveDirection = PickDirection();
        Vector2 position = new Vector2(
            Random.Range(minSpawnX, maxSpawnX),
            startDeepPos - depth * unitDepth
        );

        Fish fish = fishPrefabPool.Get();
        fish.Init(type, position, moveDirection);
        fishList.Add(fish);
    }

    private FishType PickType(float depth)
    {
        if (spawnEntries == null || spawnEntries.Length == 0)
        {
            return (FishType)Random.Range(0, Enum.GetValues(typeof(FishType)).Length);
        }

        //优先在深度范围内按权重选择；若该深度没有任何可用鱼种，则忽略深度限制再选一次
        if (TryPickWeighted(depth, out FishType type))
        {
            return type;
        }
        if (TryPickWeighted(float.NaN, out type))
        {
            return type;
        }
        return FishType.Bone;
    }

    private bool TryPickWeighted(float depth, out FishType result)
    {
        result = default;
        float totalWeight = 0f;

        for (int i = 0; i < spawnEntries.Length; i++)
        {
            FishSpawnEntry entry = spawnEntries[i];
            if (entry == null || entry.weight <= 0f) continue;
            if (!float.IsNaN(depth) && (depth < entry.minDepth || depth > entry.maxDepth)) continue;
            totalWeight += entry.weight;
        }

        if (totalWeight <= 0f) return false;

        float roll = Random.value * totalWeight;
        for (int i = 0; i < spawnEntries.Length; i++)
        {
            FishSpawnEntry entry = spawnEntries[i];
            if (entry == null || entry.weight <= 0f) continue;
            if (!float.IsNaN(depth) && (depth < entry.minDepth || depth > entry.maxDepth)) continue;

            roll -= entry.weight;
            if (roll <= 0f)
            {
                result = entry.type;
                return true;
            }
        }
        return false;
    }

    private int PickDirection()
    {
        if (stationaryChance > 0f && Random.value < stationaryChance)
        {
            return 0;
        }
        return Random.value < 0.5f ? -1 : 1;
    }
}
