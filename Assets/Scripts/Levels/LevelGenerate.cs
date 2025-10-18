using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class LevelGenerate : MonoBehaviour
{
    public GameObject fishPrefab;
    public Transform fishTransform;
    private float maxDepth;
    private float startGeneratedepths = 10;
    private float unitDepth;

    private ObjectPool<Fish> fishPrefabPool;
    private List<Fish> fishList = new();

    private void Start()
    {
        unitDepth = GameManager.Instance.UnitDepth;
        maxDepth = GameManager.Instance.maxDepth;

        fishPrefabPool = new ObjectPool<Fish>
        (
            createFunc: () =>
            {
                var fishPanelobj = Instantiate(fishPrefab, fishTransform);
                var f = fishPanelobj.GetComponent<Fish>();
                return f;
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
        // 计算总共有多少个深度单位
        int totalDepthUnits = Mathf.CeilToInt((maxDepth - startGeneratedepths) / unitDepth);
        int fishCountToGenerate = Random.Range(totalDepthUnits / 4, totalDepthUnits);

        // 创建所有可能的深度列表
        List<float> allDepths = new List<float>();
        for (float depth = startGeneratedepths; depth <= maxDepth; depth += unitDepth)
        {
            allDepths.Add(depth);
        }

        // 随机打乱深度列表并选择指定数量的深度
        ShuffleList(allDepths);

        for (int i = 0; i < fishCountToGenerate; i++)
        {
            float currentDepth = allDepths[i];
            int fishPerDepth = 1;

            for (int j = 0; j < fishPerDepth; j++)
            {
                Fish fish = fishPrefabPool.Get();

                int fishDirection = Random.Range(1, 4) - 2;
                Vector2 position = new Vector2(
                    Random.Range(-3f, 3f),
                    -currentDepth * unitDepth
                );
                fish.SetPos(position, fishDirection);
                fishList.Add(fish);
            }
        }
    }

    public void ClearFish()
    {
        foreach (var fish in fishList)
        {
            fishPrefabPool.Release(fish);
        }
        fishList.Clear();
    }


    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
