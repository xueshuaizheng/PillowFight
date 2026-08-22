using System.Collections;
using UnityEngine;

public class FireballSpawner : MonoBehaviour
{
    [Header("生成设置")]
    [SerializeField] private GameObject fireballPrefab; 
    [SerializeField] private float spawnInterval = 5f;  
    [SerializeField] private float spawnHeight = 15f;   

    [Header("落点范围 (请看 Scene 视图中的绿色方框)")]
    [SerializeField] private Vector2 mapXRange = new Vector2(-10f, 10f); 
    [SerializeField] private Vector2 mapZRange = new Vector2(-10f, 10f); 

    private void Start() => StartCoroutine(SpawnFireballRoutine());

    private IEnumerator SpawnFireballRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnFireball();
        }
    }

    private void SpawnFireball()
    {
        if (fireballPrefab == null) return;
        float randomX = Random.Range(mapXRange.x, mapXRange.y);
        float randomZ = Random.Range(mapZRange.x, mapZRange.y);
        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, randomZ);
        
        GameObject fireball = Instantiate(fireballPrefab, spawnPosition, Quaternion.identity);
        Fireball fbScript = fireball.GetComponent<Fireball>();
        if (fbScript != null) fbScript.SetTarget(new Vector3(randomX, 0f, randomZ)); 
    }

    // ==========================================
    // 【核心新增】在 Scene 视图里画出直观的范围方框
    // ==========================================
    private void OnDrawGizmos()
    {
        // 设置辅助线的颜色为绿色
        Gizmos.color = Color.green;

        // 计算中心点
        float centerX = (mapXRange.x + mapXRange.y) * 0.5f;
        float centerZ = (mapZRange.x + mapZRange.y) * 0.5f;
        Vector3 center = new Vector3(centerX, 0f, centerZ);

        // 计算方框的大小
        float sizeX = Mathf.Abs(mapXRange.y - mapXRange.x);
        float sizeZ = Mathf.Abs(mapZRange.y - mapZRange.x);
        Vector3 size = new Vector3(sizeX, 0.2f, sizeZ); // 高度给一点点就行

        // 画出实心方框（带有一点透明度，方便看清）
        Gizmos.color = new Color(0f, 1f, 0f, 0.2f);
        Gizmos.DrawCube(center, size);

        // 画出边框线，让边缘更清晰
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
        
        // 再画一条线代表火球生成的高度高度
        Vector3 spawnLevelCenter = new Vector3(centerX, spawnHeight, centerZ);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(spawnLevelCenter, new Vector3(sizeX, 0f, sizeZ));
    }
}