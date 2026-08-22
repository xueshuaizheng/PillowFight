using UnityEngine;
using System.Collections;

public class Pillow : MonoBehaviour
{
    [Header("拾取配置")]
    public Transform holdPosition;
    public float throwForce = 10f;
    public bool isHeld = false;
    public bool canBePickedUp = true;

    [Header("物理手感调优")]
    public float gravityMultiplier = 4.0f; // 重力倍率，数值越大下坠越狠

    [Header("伤害配置")]
    private int throwerPlayerID;
    public bool isThrown = false;
    private bool hasDealtDamage = false;

    [Header("生命周期")]
    public float groundLifetime = 10f;
    public float thrownGroundLifetime = 1f;
    private bool isOnGround = false;
    private float groundTimer = 0f;
    public bool hasEverBeenThrown = false;

    public Transform throwerTransform { get; private set; }

    [HideInInspector] public GameObject sourcePrefab;

    /// <summary>
    /// 拖尾特效引用：枕头被投掷时由能力脚本赋值，落地/命中时自动停止
    /// </summary>
    [HideInInspector] public GameObject activeTrailEffect;

    private Rigidbody rb;
    private Collider pillowCollider;

    private Collider throwerCollider;
    private Coroutine ignoreCollisionRoutine;
    private float awakeTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pillowCollider = GetComponent<Collider>();

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.useGravity = true;
        rb.isKinematic = false;
        awakeTime = Time.time;
    }

    void Update()
    {
        if (isHeld)
        {
            groundTimer = 0f;
            return;
        }

        if (isOnGround)
        {
            float lifetime = hasEverBeenThrown ? thrownGroundLifetime : groundLifetime;
            groundTimer += Time.deltaTime;
            if (groundTimer >= lifetime)
                Destroy(gameObject);
            return;
        }

        // 安全网：未被持有的枕头，若超过60秒仍未落地，强制销毁
        if (!isHeld && !isOnGround && Time.time - awakeTime > 60f)
        {
            Debug.LogWarning($"[Pillow] 枕头已飞行超过60秒未落地，强制销毁。pos={transform.position}");
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        // 当枕头被扔出、还未落地，且物理组件处于激活状态时，施加额外的砸地重力
        if (isThrown && !isOnGround && rb != null && !rb.isKinematic)
        {
            // Physics.gravity 默认是 (0, -9.81, 0)
            // 额外施加向下的力（使用 Acceleration 模式，无视物体质量，直接增加加速度）
            Vector3 extraGravity = Physics.gravity * (gravityMultiplier - 1);
            rb.AddForce(extraGravity, ForceMode.Acceleration);
        }
    }

    public void PickUp(Transform playerHoldPos)
    {
        if (isHeld) return;
        if (!canBePickedUp) return;

        holdPosition = playerHoldPos;
        isHeld = true;
        isThrown = false;
        hasDealtDamage = false;
        isOnGround = false;
        groundTimer = 0f;

        if (throwerCollider != null && pillowCollider != null)
        {
            Physics.IgnoreCollision(pillowCollider, throwerCollider, false);
            throwerCollider = null;
        }
        if (ignoreCollisionRoutine != null)
            StopCoroutine(ignoreCollisionRoutine);

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        pillowCollider.enabled = false;

        transform.SetParent(holdPosition);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Throw(Vector3 throwDir, int throwerID, Collider playerCol, Transform throwerTrans)
    {
        if (!isHeld) return;

        throwerPlayerID = throwerID;
        throwerTransform = throwerTrans;
        isThrown = true;
        hasDealtDamage = false;
        hasEverBeenThrown = true;
        isOnGround = false;
        groundTimer = 0f;

        SetThrowerCollider(playerCol);

        transform.SetParent(null);
        isHeld = false;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None;
        pillowCollider.enabled = true;

        rb.velocity = throwDir * throwForce;
    }

    public void SetThrowerCollider(Collider col)
    {
        if (throwerCollider != null && pillowCollider != null)
        {
            Physics.IgnoreCollision(pillowCollider, throwerCollider, false);
        }

        throwerCollider = col;
        if (throwerCollider != null && pillowCollider != null)
        {
            Physics.IgnoreCollision(pillowCollider, throwerCollider, true);
            if (ignoreCollisionRoutine != null) StopCoroutine(ignoreCollisionRoutine);
            ignoreCollisionRoutine = StartCoroutine(ReenableCollisionAfterDelay(0.2f));
        }
    }

    private IEnumerator ReenableCollisionAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (throwerCollider != null && pillowCollider != null)
        {
            Physics.IgnoreCollision(pillowCollider, throwerCollider, false);
        }
        throwerCollider = null;
        ignoreCollisionRoutine = null;
    }

    public Collider GetThrowerCollider()
    {
        return throwerCollider;
    }

    public Transform GetThrowerTransform()
    {
        return throwerTransform;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 1. 优先处理地面碰撞（标签）
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (GetComponent<BoomerangEffect>() != null)
                return;
            StopAndLand();
            return;
        }

        // 2. 兜底：利用碰撞法线判断是否为地面（法线朝上角度 < 45°）
        if (!isHeld && !isOnGround)
        {
            float upAngle = Vector3.Angle(collision.contacts[0].normal, Vector3.up);
            if (upAngle < 45f)
            {
                StopAndLand();
                return;
            }
        }

        if (hasDealtDamage) return;

        // 3. 玩家伤害处理
        PlayerHealth hitPlayer = collision.gameObject.GetComponentInChildren<PlayerHealth>();
        if (hitPlayer != null && !isHeld && isThrown)
        {
            if (hitPlayer.deviceId != throwerPlayerID)
            {
                hasDealtDamage = true;
                canBePickedUp = false;

                foreach (var effect in GetComponents<IPillowEffect>())
                {
                    effect.OnHit(hitPlayer.gameObject);
                }

                hitPlayer.lastAttackerId = throwerPlayerID;
                hitPlayer.TakeDamage(1);
                StopActiveTrail();
                pillowCollider.enabled = false;
                Destroy(gameObject, 1);
            }
        }
    }

    private void StopAndLand()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        isOnGround = true;
        isThrown = false;
        StopActiveTrail();
    }

    private void LateUpdate()
    {
        if (isHeld && holdPosition != null)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }

    /// <summary>
    /// 停止跟随此枕头的拖尾特效（粒子/TrailRenderer 自然消散）
    /// </summary>
    private void StopActiveTrail()
    {
        if (activeTrailEffect == null) return;

        CuteSmokeTrail smokeTrail = activeTrailEffect.GetComponent<CuteSmokeTrail>();
        if (smokeTrail != null)
        {
            smokeTrail.StopTrailAndFade();
        }

        TrailFollower trailFollower = activeTrailEffect.GetComponent<TrailFollower>();
        if (trailFollower != null)
        {
            trailFollower.DetachAndFadeOut();
        }

        activeTrailEffect = null;
    }

    public GameObject GetSourcePrefab() => sourcePrefab;
    public int GetThrowerID() => throwerPlayerID;
    public void SetThrowerID(int id) => throwerPlayerID = id;
}
