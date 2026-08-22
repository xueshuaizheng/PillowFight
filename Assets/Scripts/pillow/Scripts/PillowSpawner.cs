using UnityEngine;
using System.Collections;

public class PillowSpawner : MonoBehaviour
{
    [Header("阶段配置（按阈值从低到高排列，超过最高阈值则停止生成）")]
    public SpawnStage[] spawnStages = new SpawnStage[]
    {
        new SpawnStage { maxScoreThreshold = 0, spawnInterval = 10f, spawnCount = 1, effectChance = 0.3f },
        new SpawnStage { maxScoreThreshold = 2, spawnInterval = 12f, spawnCount = 1, effectChance = 0.5f },
        new SpawnStage { maxScoreThreshold = 4, spawnInterval = 15f, spawnCount = 1, effectChance = 0.7f },
        new SpawnStage { maxScoreThreshold = 7, spawnInterval = 20f, spawnCount = 1, effectChance = 0.9f },
    };

    [Header("生成设置")]
    public GameObject pillowPrefab;

    [Header("特效 Prefab 引用（AddComponent 后自动赋值）")]
    public GameObject snowTrailPrefab;       // SnowParticleSystem
    public Material snowTrailMaterial;        // snow.png 材质
    public GameObject smokeBurstPrefab;       // SmokeParticleSystem
    public Material smokeBurstMaterial;       // smoke(1).png 材质

    [Header("地图范围")]
    public float spawnRadius = 300f;
    public float spawnHeight = 15f;

    private void Start()
    {
        if (spawnStages == null || spawnStages.Length == 0 || pillowPrefab == null) return;
        StartCoroutine(SpawnRoutine());
    }

    private SpawnStage GetCurrentStage()
    {
        int highestScore = Score.instance != null ? Score.instance.GetHighestScore() : 0;

        foreach (var stage in spawnStages)
        {
            if (highestScore <= stage.maxScoreThreshold)
                return stage;
        }

        return new SpawnStage { maxScoreThreshold = int.MaxValue, spawnInterval = 0f, spawnCount = 0, effectChance = 0f };
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnStage stage = GetCurrentStage();

            if (stage.spawnCount <= 0 || stage.spawnInterval <= 0f)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }

            for (int i = 0; i < stage.spawnCount; i++)
                SpawnPillow(stage.effectChance);

            yield return new WaitForSeconds(stage.spawnInterval);
        }
    }

    private void SpawnPillow(float effectChance)
    {
        if (pillowPrefab == null) return;

        Vector2 circle = Random.insideUnitCircle * spawnRadius;
        Vector3 pos = transform.position + new Vector3(circle.x, spawnHeight, circle.y);

        GameObject newPillow = Instantiate(pillowPrefab, pos, Quaternion.identity);

        Pillow pillowComp = newPillow.GetComponent<Pillow>();
        if (pillowComp != null)
            pillowComp.sourcePrefab = pillowPrefab;

        if (Random.value < effectChance)
        {
            int t = Random.Range(0, 4);
            string effectName = "";
            switch (t)
            {
                case 0: effectName = "EnlargeEffect(变大)"; newPillow.AddComponent<EnlargeEffect>(); break;
                case 1:
                    {
                        var eff = newPillow.AddComponent<FreezeEffect>();
                        if (snowTrailPrefab != null) eff.snowTrailPrefab = snowTrailPrefab;
                        else Debug.LogWarning("[PillowSpawner] snowTrailPrefab 为 null！FreezeEffect 不会有雪花拖尾");
                        if (snowTrailMaterial != null) eff.snowTrailMaterial = snowTrailMaterial;
                        effectName = "FreezeEffect(雪花)";
                        break;
                    }
                case 2:
                    {
                        var eff = newPillow.AddComponent<SplitEffect>();
                        if (smokeBurstPrefab != null) eff.smokeBurstPrefab = smokeBurstPrefab;
                        else Debug.LogWarning("[PillowSpawner] smokeBurstPrefab 为 null！SplitEffect 不会有烟雾拖尾");
                        if (smokeBurstMaterial != null) eff.smokeBurstMaterial = smokeBurstMaterial;
                        effectName = "SplitEffect(烟雾)";
                        break;
                    }
                case 3: effectName = "BoomerangEffect(无拖尾)"; newPillow.AddComponent<BoomerangEffect>(); break;
            }
            Debug.Log($"[PillowSpawner] ✅ 生成带特效枕头: {effectName}, pos={pos}");
        }
        else
        {
            Debug.Log($"[PillowSpawner] 生成无特效枕头, pos={pos}");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.15f);
        Gizmos.DrawSphere(transform.position, spawnRadius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
