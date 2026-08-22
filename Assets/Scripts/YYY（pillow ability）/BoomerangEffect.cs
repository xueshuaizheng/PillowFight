using UnityEngine;
using System.Collections;

public class BoomerangEffect : MonoBehaviour, IPillowEffect
{
    [Header("飞行参数")]
    public float forwardDuration = 0.6f;
    public float returnSpeed = 8f;
    public float returnAcceleration = 2f;
    public float maxReturnTime = 3f;
    public float stopDistance = 2f;   // 距离投掷者多远时自动销毁（米）

    private enum Phase { Forward, Return }
    private Phase currentPhase = Phase.Forward;
    private Transform throwerTransform;
    private Rigidbody rb;
    private float forwardTimer, returnTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnThrow(Pillow pillow)
    {
        throwerTransform = pillow.GetThrowerTransform();
        if (throwerTransform == null)
        {
            Debug.LogError("BoomerangEffect: 无法获取投掷者 Transform");
            Destroy(gameObject);
            return;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = false;
        }

        StartCoroutine(BoomerangRoutine());
    }

    public void OnHit(GameObject target) { }

    private IEnumerator BoomerangRoutine()
    {
        // 向前飞行阶段
        while (currentPhase == Phase.Forward)
        {
            forwardTimer += Time.deltaTime;
            if (forwardTimer >= forwardDuration)
            {
                currentPhase = Phase.Return;
                break;
            }
            yield return null;
        }

        // 返回阶段
        while (currentPhase == Phase.Return)
        {
            returnTimer += Time.deltaTime;
            if (returnTimer >= maxReturnTime || throwerTransform == null)
            {
                Destroy(gameObject);
                yield break;
            }

            if (rb != null && rb.isKinematic)
                rb.isKinematic = false;

            Vector3 dir = (throwerTransform.position - transform.position).normalized;
            float speed = returnSpeed + returnAcceleration * returnTimer;
            if (rb != null) rb.velocity = dir * speed;

            // 当距离小于 stopDistance 时自动销毁（不一定要碰到）
            if (Vector3.Distance(transform.position, throwerTransform.position) < stopDistance)
            {
                Destroy(gameObject);
                yield break;
            }
            yield return null;
        }
    }
}