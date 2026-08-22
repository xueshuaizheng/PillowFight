using UnityEngine;

[System.Serializable]
public struct SpawnStage
{
    [Tooltip("最高分 <= 此阈值时使用此阶段")]
    public int maxScoreThreshold;
    [Tooltip("生成间隔（秒）")]
    public float spawnInterval;
    [Tooltip("每次生成数量")]
    public int spawnCount;
    [Range(0, 1)]
    [Tooltip("特效概率")]
    public float effectChance;
}
