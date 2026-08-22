using UnityEngine;
using System.Collections.Generic;

public class SplitEffect : MonoBehaviour, IPillowEffect
{
    [Header("分裂参数")]
    public int splitCount = 3;              // 分裂数量
    public float fanAngle = 60f;            // 扇形总角度（度）
    public float speedMultiplier = 0.8f;    // 子枕头速度倍率（相对原速度）
    public GameObject pillowPrefab;         // 分裂使用的枕头预制体（为空则使用原枕头的预制体）

    [Header("Smoke Burst (split moment VFX)")]
    public GameObject smokeBurstPrefab;      // SmokeParticleSystem prefab
    public Material smokeBurstMaterial;      // New Material 1 -> smoke(1).png

    [Header("Anti-Collision")]
    [Tooltip("分裂枕头互相忽略碰撞的时长（秒）")]
    public float splitIgnoreDuration = 0.3f;
    [Tooltip("每个分裂枕头沿飞行方向的生成偏移距离")]
    public float spawnOffset = 0.5f;

    private Pillow originalPillow;

    private void Awake()
    {
        originalPillow = GetComponent<Pillow>();
    }

    public void OnThrow(Pillow pillow)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null) return;

        // === Smoke burst before splitting ===
        if (smokeBurstPrefab != null)
        {
            GameObject burst = Instantiate(smokeBurstPrefab, transform.position, Quaternion.identity);
            if (smokeBurstMaterial != null)
            {
                ParticleSystemRenderer psr = burst.GetComponent<ParticleSystemRenderer>();
                if (psr != null && smokeBurstMaterial.mainTexture != null)
                    psr.material.mainTexture = smokeBurstMaterial.mainTexture;
            }
            ParticleSystem ps = burst.GetComponent<ParticleSystem>();
            float lifetime = ps != null ? ps.main.startLifetime.constant : 2f;
            Destroy(burst, lifetime + 1f);
        }

        Vector3 originalVelocity = rb.velocity;
        Vector3 originalDirection = originalVelocity.normalized;

        // 计算扇形的起始角度（以原方向为中心轴）
        float startAngle = -fanAngle / 2f;

        // 确定要使用的预制体
        GameObject usedPrefab = pillowPrefab != null ? pillowPrefab : originalPillow?.GetSourcePrefab();
        if (usedPrefab == null)
        {
            Debug.LogError("SplitEffect: 无法找到枕头预制体！");
            return;
        }

        // 将原方向分解为水平方向和垂直方向
        Vector3 horizontalDir = Vector3.ProjectOnPlane(originalDirection, Vector3.up).normalized;
        Vector3 verticalDir = originalDirection - horizontalDir;

        if (splitCount <= 1)
        {
            Debug.LogWarning("SplitEffect: splitCount must be >= 2, aborting split.");
            return;
        }

        // 如果原方向是纯粹垂直（水平分量为零），则简单复制方向
        bool isPureVertical = horizontalDir.sqrMagnitude < 0.01f;

        // 禁用原枕头碰撞体，防止挤压分裂枕头
        Collider originalCollider = GetComponent<Collider>();
        if (originalCollider != null) originalCollider.enabled = false;

        // 获取原枕头的投掷者碰撞体
        Collider originalThrowerCollider = originalPillow != null ? originalPillow.GetThrowerCollider() : null;

        // 收集所有分裂枕头的 Collider，用于互不碰撞
        List<Collider> splitColliders = new List<Collider>();

        for (int i = 0; i < splitCount; i++)
        {
            Vector3 newDirection;

            if (isPureVertical)
            {
                // 如果原是垂直向上或向下，则无法做扇形发散，直接使用原方向
                newDirection = originalDirection;
            }
            else
            {
                // 计算水平旋转角度
                float angle = startAngle + (fanAngle / (splitCount - 1)) * i;
                // 绕 Y 轴旋转水平方向
                Vector3 newHorizontalDir = Quaternion.Euler(0, angle, 0) * horizontalDir;
                // 保持垂直分量不变，组合成新方向
                newDirection = (newHorizontalDir + verticalDir).normalized;
            }

            // 沿飞行方向偏移生成位置，避免重叠
            Vector3 spawnPos = transform.position + newDirection * spawnOffset;

            // 实例化子枕头
            GameObject newPillowObj = Instantiate(usedPrefab, spawnPos, Quaternion.identity);
            Pillow newPillow = newPillowObj.GetComponent<Pillow>();

            if (newPillow != null)
            {
                // 继承投掷状态和投掷者 ID
                newPillow.isThrown = true;
                newPillow.SetThrowerID(originalPillow.GetThrowerID());

                // 设置投掷者碰撞体，使子枕头也忽略投掷者的碰撞
                if (originalThrowerCollider != null)
                {
                    newPillow.SetThrowerCollider(originalThrowerCollider);
                }

                newPillow.isHeld = false;

                // 给每个分裂枕头添加烟雾拖尾
                if (smokeBurstPrefab != null)
                {
                    GameObject trail = Instantiate(smokeBurstPrefab, spawnPos, Quaternion.identity);
                    ParticleSystem trailPs = trail.GetComponent<ParticleSystem>();
                    if (trailPs != null)
                    {
                        var trailMain = trailPs.main;
                        trailMain.loop = true;
                        trailMain.startLifetime = 1f;
                        trailMain.startSize = 3f;
                    }
                    CuteSmokeTrail smokeTrail = trail.GetComponent<CuteSmokeTrail>();
                    if (smokeTrail == null) smokeTrail = trail.AddComponent<CuteSmokeTrail>();
                    smokeTrail.targetToFollow = newPillowObj.transform;
                    if (smokeBurstMaterial != null && smokeBurstMaterial.mainTexture != null)
                    {
                        ParticleSystemRenderer psr = trail.GetComponent<ParticleSystemRenderer>();
                        if (psr != null) psr.material.mainTexture = smokeBurstMaterial.mainTexture;
                    }
                    smokeTrail.StartTrail();
                    newPillow.activeTrailEffect = trail;
                }

                // 收集 Collider
                Collider col = newPillowObj.GetComponent<Collider>();
                if (col != null) splitColliders.Add(col);

                Rigidbody newRb = newPillowObj.GetComponent<Rigidbody>();
                if (newRb != null)
                {
                    newRb.isKinematic = false;
                    newRb.useGravity = true;
                    newRb.velocity = newDirection * originalVelocity.magnitude * speedMultiplier;
                }
            }
            else
            {
                Debug.LogWarning("生成的枕头缺少 Pillow 组件");
            }
        }

        // 让所有分裂枕头在短时间内互相忽略碰撞
        for (int a = 0; a < splitColliders.Count; a++)
        {
            for (int b = a + 1; b < splitColliders.Count; b++)
            {
                Physics.IgnoreCollision(splitColliders[a], splitColliders[b], true);
            }
        }
        StartCoroutine(ReenableSplitCollisions(splitColliders, splitIgnoreDuration));

        Destroy(gameObject);
    }

    private System.Collections.IEnumerator ReenableSplitCollisions(List<Collider> colliders, float delay)
    {
        yield return new WaitForSeconds(delay);

        for (int a = 0; a < colliders.Count; a++)
        {
            if (colliders[a] == null) continue;
            for (int b = a + 1; b < colliders.Count; b++)
            {
                if (colliders[b] == null) continue;
                Physics.IgnoreCollision(colliders[a], colliders[b], false);
            }
        }
    }

    public void OnHit(GameObject target)
    {
        // 分裂效果在投掷时已经处理，命中时无需额外逻辑
    }
}
