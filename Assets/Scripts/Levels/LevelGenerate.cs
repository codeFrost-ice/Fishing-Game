using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class LevelGenerate : MonoBehaviour
{
    public GameObject fishPrefab;
    public Transform fishTransform;

    private const float StartGenerateDepth = 10f;   //从该深度开始生成鱼
    private const float MinSpawnX = -3f;
    private const float MaxSpawnX = 3f;

    private float maxDepth;
    private float unitDepth;
    private float startDeepPos;

    private ObjectPool<Fish> fishPrefabPool;
    private readonly List<Fish> fishList = new();
    private readonly List<float> depthCandidates = new();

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
            maxSize: 100
        );
    }

    public void GenerateLevel()
    {
        if (fishPrefabPool == null) return;

        // 按深度单位生成所有候选深度，避免浮点累加误差
        int totalDepthUnits = Mathf.CeilToInt((maxDepth - StartGenerateDepth) / unitDepth);
        depthCandidates.Clear();
        for (int i = 0; i < totalDepthUnits; i++)
        {
            depthCandidates.Add(StartGenerateDepth + i * unitDepth);
        }

        int maxFishCount = depthCandidates.Count;
        int fishCountToGenerate = Mathf.Min(Random.Range(maxFishCount / 4, maxFishCount), maxFishCount);
        ShuffleList(depthCandidates);

        for (int i = 0; i < fishCountToGenerate; i++)
        {
            float depth = depthCandidates[i];
            Fish fish = fishPrefabPool.Get();

            // -1 向左，0 静止，1 向右
            int fishDirection = Random.Range(-1, 2);
            Vector2 position = new Vector2(
                Random.Range(MinSpawnX, MaxSpawnX),
                startDeepPos - depth * unitDepth        //与 GameManager 的深度换算保持一致
            );
            fish.SetPos(position, fishDirection);
            fishList.Add(fish);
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

    private static void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }
}
