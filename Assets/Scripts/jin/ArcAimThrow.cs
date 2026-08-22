// // using UnityEngine;
// // using System.Collections.Generic; // 【重要】：引入集合，用于单次挥击伤害去重

// // [RequireComponent(typeof(LineRenderer))]
// // public class ArcAimThrow : MonoBehaviour
// // {
// //     [Header("控制开关")]
// //     public bool isControl = true;

// //     [Header("玩家身份配置")]
// //     public int deviceId = -1;

// //     [Header("引用配置")]
// //     public Transform holdPoint;

// //     [Header("投掷参数配置")]
// //     public float throwSpeed = 10f;
// //     public float upForce = 3f;
// //     public float arrowLength = 1f;

// //     [Header("近战参数配置")]
// //     public float meleeRange = 1.5f;
// //     public float meleeRadius = 1.0f;
// //     public int meleeDamage = 1;
// //     public LayerMask playerLayer;     // 在 Inspector 中设置为 Player 所在的图层

// //     // ==================【全新引入：无需关键帧的实时物理近战配置】==================
// //     [Header("实时物理近战配置 (无需动画事件)")]
// //     [Tooltip("以手上枕头中心为原点的物理撞击判定半径 (可根据枕头大小微调)")]
// //     public float pillowCheckRadius = 0.8f;

// //     [Tooltip("近战动画播放进度在百分之多少之间，枕头才具有杀伤力 (0.0 到 1.0)")]
// //     public float attackWindowStart = 0.15f; // 动画播放到 15% 时开启物理（避开起手蓄力）
// //     public float attackWindowEnd = 0.75f;   // 动画播放到 75% 时关闭物理（避开收招僵直）

// //     private Animator _animator;
// //     private bool _isSwingingLastFrame = false;
// //     private HashSet<int> _hitTargetsThisSwing = new HashSet<int>(); // 记录当前这一棒已经砸中过谁
// //     // =========================================================================

// //     private LineRenderer aimArrow;
// //     private Pillow currentHeldPillow;
// //     private PlayerAnimationController animController;

// //     private Vector3 initialLocalForward;
// //     private Vector3 initialLocalRight;

// //     private void Awake()
// //     {
// //         animController = GetComponent<PlayerAnimationController>();

// //         // 自动抓取角色身上的动画状态机组件
// //         _animator = GetComponent<Animator>() ?? GetComponentInParent<Animator>() ?? GetComponentInChildren<Animator>();

// //         initialLocalForward = transform.localRotation * Vector3.forward;
// //         initialLocalRight = transform.localRotation * Vector3.right;
// //         initialLocalForward.y = 0;
// //         initialLocalRight.y = 0;
// //         initialLocalForward.Normalize();
// //         initialLocalRight.Normalize();
// //     }

// //     private void OnEnable()
// //     {
// //         if (EventManager.instance != null)
// //         {
// //             EventManager.instance.OnPlayerThrow += HandleThrow;
// //             EventManager.instance.OnPlayerMelee += HandleMelee;
// //             EventManager.instance.OnPlayerTarget += HandleTarget;
// //         }
// //     }

// //     private void OnDisable()
// //     {
// //         if (EventManager.instance != null)
// //         {
// //             EventManager.instance.OnPlayerThrow -= HandleThrow;
// //             EventManager.instance.OnPlayerMelee -= HandleMelee;
// //             EventManager.instance.OnPlayerTarget -= HandleTarget;
// //         }
// //     }

// //     void Start()
// //     {
// //         aimArrow = GetComponent<LineRenderer>();
// //         aimArrow.positionCount = 2;
// //         aimArrow.startWidth = 0.05f;
// //         aimArrow.endWidth = 0.05f;
// //         aimArrow.useWorldSpace = true;
// //     }

// //     void Update()
// //     {
// //         if (!isControl)
// //         {
// //             if (aimArrow.enabled) aimArrow.enabled = false;
// //             return;
// //         }

// //         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

// //         if (currentHeldPillow != null)
// //         {
// //             if (!aimArrow.enabled) aimArrow.enabled = true;
// //             UpdateAimArrowUI();
// //         }
// //         else
// //         {
// //             if (aimArrow.enabled) aimArrow.enabled = false;
// //         }

// //         // ==================【核心逻辑】：每帧追踪手上枕头的实体轨迹==================
// //         HandleRealtimeMeleeCollision();
// //     }

// //     // ===【纯物理坐标追踪近战判定算法】===
// //     void HandleRealtimeMeleeCollision()
// //     {
// //         if (_animator == null || currentHeldPillow == null) return;

// //         // 实时抓取状态机第 0 层的当前动作状态
// //         AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

// //         // 1. 判断当前角色是否真的正在播放近战挥舞动作 "Melee"
// //         if (stateInfo.IsName("Melee"))
// //         {
// //             // 状态锁：如果上一帧不是近战，说明这是一次全新的近战按键挥击，清空伤害白名单
// //             if (!_isSwingingLastFrame)
// //             {
// //                 _hitTargetsThisSwing.Clear();
// //                 _isSwingingLastFrame = true;
// //             }

// //             // 获取当前动画的精准播放进度 (0.0 代表刚开始，1.0 代表播放完毕)
// //             float progress = stateInfo.normalizedTime % 1.0f;

// //             // 2. 只有当手臂轮出来、处于我们设定的核心杀伤窗口内时，枕头才带攻击判定
// //             if (progress >= attackWindowStart && progress <= attackWindowEnd)
// //             {
// //                 // 🔥 绝杀点：直接获取当前挂载在右手骨骼底下的枕头实体【在场景里的绝对3D坐标】
// //                 Vector3 pillowCurrentWorldPos = currentHeldPillow.transform.position;

// //                 // 在枕头所在的空间位置实时生成一个球形物理雷达进行区域重叠判定
// //                 Collider[] hits = Physics.OverlapSphere(pillowCurrentWorldPos, pillowCheckRadius, playerLayer);

// //                 foreach (var hit in hits)
// //                 {
// //                     PlayerHealth targetHealth = hit.GetComponent<PlayerHealth>() ?? hit.GetComponentInChildren<PlayerHealth>();

// //                     // 排除自己，且确保在这一棒子挥击中，对同一个敌人只造成一次伤害（防止一帧多扣血导致秒杀）
// //                     if (targetHealth != null && targetHealth.deviceId != this.deviceId)
// //                     {
// //                         if (!_hitTargetsThisSwing.Contains(targetHealth.deviceId))
// //                         {
// //                             targetHealth.lastAttackerId = this.deviceId;
// //                             targetHealth.TakeDamage(meleeDamage);

// //                             _hitTargetsThisSwing.Add(targetHealth.deviceId); // 将该敌人加入本次攻击的去重名单
// //                             Debug.Log($"<color=lime>[物理轨迹命中]</color> 枕头实体真实擦到了玩家 {targetHealth.deviceId}！扣除 {meleeDamage} 点血量！");
// //                         }
// //                     }
// //                 }
// //             }
// //         }
// //         else
// //         {
// //             // 动画切出去了，重置挥舞状态
// //             _isSwingingLastFrame = false;
// //         }
// //     }

// //     private void HandleTarget(Vector2 aimInput, int broadcastId)
// //     {
// //         if (broadcastId != deviceId || currentHeldPillow == null) return;
// //         if (aimInput.sqrMagnitude < 0.01f) return;

// //         Vector3 targetLocalDir = (initialLocalRight * aimInput.x) + (initialLocalForward * aimInput.y);
// //         targetLocalDir.y = 0;

// //         if (targetLocalDir.sqrMagnitude > 0.01f)
// //         {
// //             targetLocalDir.Normalize();
// //             transform.localRotation = Quaternion.LookRotation(targetLocalDir, Vector3.up);
// //         }
// //     }

// //     private void HandleThrow(int broadcastId)
// //     {
// //         if (broadcastId != deviceId) return;

// //         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;
// //         if (currentHeldPillow != null && animController != null)
// //         {
// //             animController.PlayThrowAnimation();
// //         }
// //     }

// //     // 由 Y 键投掷动作引发的关键帧事件延迟调用
// //     public void ExecuteRealThrow()
// //     {
// //         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;
// //         if (currentHeldPillow != null)
// //         {
// //             ThrowPillowWithArc(currentHeldPillow);
// //         }
// //     }

// //     // 按下手柄 X 键：现在只单纯负责触发播放挥舞动画，不再带有任何瞬间扣血！
// //     private void HandleMelee(int broadcastId)
// //     {
// //         if (broadcastId != deviceId) return;

// //         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;
// //         if (currentHeldPillow != null && animController != null)
// //         {
// //             animController.PlayMeleeAnimation();
// //         }
// //     }

// //     private void UpdateAimArrowUI()
// //     {
// //         if (holdPoint != null)
// //         {
// //             aimArrow.SetPosition(0, holdPoint.position);
// //             aimArrow.SetPosition(1, holdPoint.position + transform.forward * arrowLength);
// //         }
// //     }

// //     void ThrowPillowWithArc(Pillow pillowScript)
// //     {
// //         Vector3 desiredVelocity = (transform.forward * throwSpeed) + (Vector3.up * upForce);
// //         Vector3 adjustedDirection = desiredVelocity / pillowScript.throwForce;

// //         Collider playerCollider = GetComponentInParent<Collider>();
// //         if (playerCollider == null)
// //         {
// //             playerCollider = GetComponent<Collider>();
// //         }

// //         pillowScript.Throw(adjustedDirection, deviceId, playerCollider, transform);

// //         // 触发枕头上所有特效（冰冻雪花/变大彩条/分裂烟雾等）
// //         var allEffects = pillowScript.GetComponents<IPillowEffect>();
// //         Debug.Log($"[ArcAimThrow] 扔出枕头 '{pillowScript.name}', 特效数量={allEffects.Length}");
// //         foreach (var effect in allEffects)
// //         {
// //             Debug.Log($"[ArcAimThrow] → 触发 {effect.GetType().Name}.OnThrow()");
// //             effect.OnThrow(pillowScript);
// //         }

// //         if (allEffects.Length == 0)
// //             Debug.LogWarning("[ArcAimThrow] ⚠ 这个枕头没有任何 IPillowEffect 组件！拖尾不会生成！");

// //         currentHeldPillow = null;
// //     }

// //     // 【调试可视化】：在场景中画出一个橙色线框球，实时跟着你手上的枕头晃动，方便你肉眼看清检测范围
// //     // 【已修复】：在场景中画出一个橙色线框球，实时跟着你手上的枕头晃动，方便你肉眼看清检测范围
// //     private void OnDrawGizmos()
// //     {
// //         if (currentHeldPillow != null && _animator != null && _animator.GetCurrentAnimatorStateInfo(0).IsName("Melee"))
// //         {
// //             // Unity没有Color.orange，我们用 new Color(1f, 0.5f, 0f) 手动调配一个纯正的橙色
// //             Gizmos.color = new Color(1f, 0.5f, 0f);
// //             Gizmos.DrawWireSphere(currentHeldPillow.transform.position, pillowCheckRadius);
// //         }
// //     }
// // }
// using UnityEngine;
// using System.Collections.Generic;

// [RequireComponent(typeof(LineRenderer))]
// public class ArcAimThrow : MonoBehaviour
// {
//     [Header("控制开关")]
//     public bool isControl = true;

//     [Header("玩家身份配置")]
//     public int deviceId = -1;

//     [Header("引用配置")]
//     public Transform holdPoint;

//     [Header("投掷参数配置")]
//     public float throwSpeed = 10f;
//     public float upForce = 3f;
//     public float arrowLength = 1f;

//     [Header("轨迹预测配置")]
//     public int lineSegmentCount = 30;
//     public float timeBetweenPoints = 0.02f;

//     [Tooltip("视觉补偿系数：如果线比实际落点远，把这个值调小；如果线比实际落点近，把这个值调大")]
//     public float lineDistanceCorrection = 0.85f;

//     [Header("闪烁发光特效")]
//     public float flashSpeed = 35f;
//     public float minFlashAlpha = 0.2f;
//     public float maxFlashAlpha = 1.0f;
//     public Color baseGlowColor = Color.yellow;
//     public float glowIntensityMultiplier = 4.0f;

//     [Header("近战参数配置")]
//     public float meleeRange = 1.5f;
//     public float meleeRadius = 1.0f;
//     public int meleeDamage = 1;
//     public LayerMask playerLayer;

//     [Header("实时物理近战配置 (无需动画事件)")]
//     [Tooltip("以手上枕头中心为原点的物理撞击判定半径")]
//     public float pillowCheckRadius = 0.8f;

//     [Tooltip("近战动画播放进度在百分之多少之间，枕头才具有杀伤力")]
//     public float attackWindowStart = 0.15f;
//     public float attackWindowEnd = 0.75f;

//     [Header("编辑器预览配置")]
//     public float previewGravityMultiplier = 4.5f;

//     private LineRenderer aimArrow;
//     private Pillow currentHeldPillow;
//     private Pillow previousHeldPillow;

//     private PlayerAnimationController animController;
//     private Animator _animator;

//     private bool _isSwingingLastFrame = false;
//     private HashSet<int> _hitTargetsThisSwing = new HashSet<int>();

//     private float currentFlashTimer = 0f;

//     private Vector3 initialLocalForward;
//     private Vector3 initialLocalRight;

//     private void Awake()
//     {
//         animController = GetComponent<PlayerAnimationController>();
//         _animator = GetComponent<Animator>() ?? GetComponentInParent<Animator>() ?? GetComponentInChildren<Animator>();

//         initialLocalForward = transform.localRotation * Vector3.forward;
//         initialLocalRight = transform.localRotation * Vector3.right;

//         initialLocalForward.y = 0;
//         initialLocalRight.y = 0;

//         initialLocalForward.Normalize();
//         initialLocalRight.Normalize();
//     }

//     private void OnEnable()
//     {
//         if (EventManager.instance != null)
//         {
//             EventManager.instance.OnPlayerThrow += HandleThrow;
//             EventManager.instance.OnPlayerMelee += HandleMelee;
//             EventManager.instance.OnPlayerTarget += HandleTarget;
//             EventManager.instance.OnPlayerAimHint += HandleAimHint;
//         }
//     }

//     private void OnDisable()
//     {
//         if (EventManager.instance != null)
//         {
//             EventManager.instance.OnPlayerThrow -= HandleThrow;
//             EventManager.instance.OnPlayerMelee -= HandleMelee;
//             EventManager.instance.OnPlayerTarget -= HandleTarget;
//             EventManager.instance.OnPlayerAimHint -= HandleAimHint;
//         }
//     }

//     private void Start()
//     {
//         aimArrow = GetComponent<LineRenderer>();

//         aimArrow.startWidth = 0.5f;
//         aimArrow.endWidth = 0.5f;
//         aimArrow.useWorldSpace = true;
//         aimArrow.enabled = false;
//     }

//     private void Update()
//     {
//         if (!isControl)
//         {
//             if (aimArrow != null && aimArrow.enabled)
//                 aimArrow.enabled = false;

//             return;
//         }

//         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

//         // ==================【捡起枕头自动闪一下预测线】==================
//         if (currentHeldPillow != null && previousHeldPillow == null)
//         {
//             TriggerTrajectoryFlash(1.0f);
//         }

//         previousHeldPillow = currentHeldPillow;

//         // ==================【预测线显示逻辑】==================
//         if (currentHeldPillow != null)
//         {
//             if (currentFlashTimer > 0f)
//             {
//                 currentFlashTimer -= Time.deltaTime;

//                 if (aimArrow != null && !aimArrow.enabled)
//                     aimArrow.enabled = true;

//                 DrawParabolaTrajectory();
//                 ApplyFlashingEffect();
//             }
//             else
//             {
//                 if (aimArrow != null && aimArrow.enabled)
//                     aimArrow.enabled = false;
//             }
//         }
//         else
//         {
//             currentFlashTimer = 0f;

//             if (aimArrow != null && aimArrow.enabled)
//                 aimArrow.enabled = false;
//         }

//         // ==================【队友的实时物理近战逻辑】==================
//         HandleRealtimeMeleeCollision();
//     }

//     // ==================【主动显示预测线，比如 LB / AimHint】==================
//     private void HandleAimHint(int broadcastId)
//     {
//         if (broadcastId != deviceId) return;

//         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

//         if (currentHeldPillow != null)
//         {
//             TriggerTrajectoryFlash(0.5f);
//         }
//     }

//     public void TriggerTrajectoryFlash(float duration)
//     {
//         currentFlashTimer = duration;
//     }

//     // ==================【HDR 闪烁发光】==================
//     private void ApplyFlashingEffect()
//     {
//         if (aimArrow == null) return;

//         float lerpFactor = (Mathf.Sin(Time.time * flashSpeed) + 1f) / 2f;
//         float currentAlpha = Mathf.Lerp(minFlashAlpha, maxFlashAlpha, lerpFactor);
//         float currentIntensity = Mathf.Lerp(1.0f, glowIntensityMultiplier, lerpFactor);

//         Color hdrColor = new Color(
//             baseGlowColor.r * currentIntensity,
//             baseGlowColor.g * currentIntensity,
//             baseGlowColor.b * currentIntensity,
//             currentAlpha
//         );

//         aimArrow.startColor = hdrColor;
//         aimArrow.endColor = hdrColor;
//     }

//     // ==================【抛物线预测线】==================
//     private void DrawParabolaTrajectory()
//     {
//         if (aimArrow == null || holdPoint == null) return;

//         aimArrow.positionCount = lineSegmentCount;

//         Vector3 startPos = holdPoint.position;

//         Vector3 startingVelocity =
//             (transform.forward * throwSpeed * lineDistanceCorrection) +
//             (Vector3.up * upForce * lineDistanceCorrection);

//         Vector3 gravity = Physics.gravity;

//         if (currentHeldPillow != null)
//         {
//             gravity = Physics.gravity * currentHeldPillow.gravityMultiplier;
//         }

//         for (int i = 0; i < lineSegmentCount; i++)
//         {
//             float t = i * timeBetweenPoints;

//             Vector3 point =
//                 startPos +
//                 startingVelocity * t +
//                 0.5f * gravity * t * t;

//             aimArrow.SetPosition(i, point);

//             if (i > 0 && point.y < transform.position.y - 0.5f)
//             {
//                 aimArrow.positionCount = i + 1;
//                 break;
//             }
//         }
//     }

//     // ==================【队友的实时物理近战判定】==================
//     private void HandleRealtimeMeleeCollision()
//     {
//         if (_animator == null || currentHeldPillow == null) return;

//         AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

//         if (stateInfo.IsName("Melee"))
//         {
//             if (!_isSwingingLastFrame)
//             {
//                 _hitTargetsThisSwing.Clear();
//                 _isSwingingLastFrame = true;
//             }

//             float progress = stateInfo.normalizedTime % 1.0f;

//             if (progress >= attackWindowStart && progress <= attackWindowEnd)
//             {
//                 Vector3 pillowCurrentWorldPos = currentHeldPillow.transform.position;

//                 Collider[] hits = Physics.OverlapSphere(
//                     pillowCurrentWorldPos,
//                     pillowCheckRadius,
//                     playerLayer
//                 );

//                 foreach (var hit in hits)
//                 {
//                     PlayerHealth targetHealth =
//                         hit.GetComponent<PlayerHealth>() ??
//                         hit.GetComponentInChildren<PlayerHealth>();

//                     if (targetHealth != null && targetHealth.deviceId != this.deviceId)
//                     {
//                         if (!_hitTargetsThisSwing.Contains(targetHealth.deviceId))
//                         {
//                             targetHealth.lastAttackerId = this.deviceId;
//                             targetHealth.TakeDamage(meleeDamage);

//                             _hitTargetsThisSwing.Add(targetHealth.deviceId);

//                             Debug.Log(
//                                 $"<color=lime>[物理轨迹命中]</color> 枕头实体真实擦到了玩家 {targetHealth.deviceId}！扣除 {meleeDamage} 点血量！"
//                             );
//                         }
//                     }
//                 }
//             }
//         }
//         else
//         {
//             _isSwingingLastFrame = false;
//         }
//     }

//     private void HandleTarget(Vector2 aimInput, int broadcastId)
//     {
//         if (broadcastId != deviceId || currentHeldPillow == null) return;
//         if (aimInput.sqrMagnitude < 0.01f) return;

//         Vector3 targetLocalDir =
//             initialLocalRight * aimInput.x +
//             initialLocalForward * aimInput.y;

//         targetLocalDir.y = 0;

//         if (targetLocalDir.sqrMagnitude > 0.01f)
//         {
//             targetLocalDir.Normalize();
//             transform.localRotation = Quaternion.LookRotation(targetLocalDir, Vector3.up);
//         }
//     }

//     private void HandleThrow(int broadcastId)
//     {
//         if (broadcastId != deviceId) return;

//         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

//         if (currentHeldPillow != null && animController != null)
//         {
//             animController.PlayThrowAnimation();
//         }
//     }

//     // 由投掷动画关键帧事件调用
//     public void ExecuteRealThrow()
//     {
//         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

//         if (currentHeldPillow != null)
//         {
//             ThrowPillowWithArc(currentHeldPillow);

//             currentFlashTimer = 0f;

//             if (aimArrow != null)
//                 aimArrow.enabled = false;
//         }
//     }

//     private void HandleMelee(int broadcastId)
//     {
//         if (broadcastId != deviceId) return;

//         currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

//         if (currentHeldPillow != null && animController != null)
//         {
//             animController.PlayMeleeAnimation();
//         }
//     }

//     private void ThrowPillowWithArc(Pillow pillowScript)
//     {
//         Vector3 desiredVelocity =
//             transform.forward * throwSpeed +
//             Vector3.up * upForce;

//         Vector3 adjustedDirection = desiredVelocity / pillowScript.throwForce;

//         Collider playerCollider = GetComponentInParent<Collider>();

//         if (playerCollider == null)
//         {
//             playerCollider = GetComponent<Collider>();
//         }

//         pillowScript.Throw(adjustedDirection, deviceId, playerCollider, transform);

//         IPillowEffect[] allEffects = pillowScript.GetComponents<IPillowEffect>();

//         Debug.Log($"[ArcAimThrow] 扔出枕头 '{pillowScript.name}', 特效数量={allEffects.Length}");

//         foreach (var effect in allEffects)
//         {
//             Debug.Log($"[ArcAimThrow] → 触发 {effect.GetType().Name}.OnThrow()");
//             effect.OnThrow(pillowScript);
//         }

//         if (allEffects.Length == 0)
//         {
//             Debug.LogWarning("[ArcAimThrow] ⚠ 这个枕头没有任何 IPillowEffect 组件！拖尾不会生成！");
//         }

//         currentHeldPillow = null;
//         previousHeldPillow = null;
//     }

//     private void OnDrawGizmos()
//     {
//         // 近战检测球
//         if (Application.isPlaying &&
//             currentHeldPillow != null &&
//             _animator != null &&
//             _animator.GetCurrentAnimatorStateInfo(0).IsName("Melee"))
//         {
//             Gizmos.color = new Color(1f, 0.5f, 0f);
//             Gizmos.DrawWireSphere(currentHeldPillow.transform.position, pillowCheckRadius);
//         }

//         // 抛物线预览
//         if (holdPoint != null)
//         {
//             Gizmos.color = Color.yellow;

//             Vector3 startPos = holdPoint.position;

//             Vector3 startingVelocity =
//                 transform.forward * throwSpeed * lineDistanceCorrection +
//                 Vector3.up * upForce * lineDistanceCorrection;

//             float gMultiplier = previewGravityMultiplier;

//             if (Application.isPlaying && currentHeldPillow != null)
//             {
//                 gMultiplier = currentHeldPillow.gravityMultiplier;
//             }

//             Vector3 gravity = Physics.gravity * gMultiplier;

//             Vector3 previousPoint = startPos;

//             for (int i = 1; i <= lineSegmentCount; i++)
//             {
//                 float t = i * timeBetweenPoints;

//                 Vector3 point =
//                     startPos +
//                     startingVelocity * t +
//                     0.5f * gravity * t * t;

//                 Gizmos.DrawLine(previousPoint, point);
//                 previousPoint = point;

//                 if (point.y < transform.position.y - 0.5f)
//                     break;
//             }
//         }
//     }
// }

using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class ArcAimThrow : MonoBehaviour
{
    [Header("控制开关")]
    public bool isControl = true;

    [Header("玩家身份配置")]
    public int deviceId = -1;

    [Header("引用配置")]
    public Transform holdPoint;

    [Header("投掷参数配置")]
    public float throwSpeed = 10f;
    public float upForce = 3f;
    public float arrowLength = 1f;

    [Header("轨迹预测配置")]
    public int lineSegmentCount = 30;
    public float timeBetweenPoints = 0.02f;

    [Tooltip("视觉补偿系数：如果线比实际落点远，把这个值调小；如果线比实际落点近，把这个值调大")]
    public float lineDistanceCorrection = 0.85f;

    [Header("闪烁发光特效")]
    public float flashSpeed = 35f;
    public float minFlashAlpha = 0.2f;
    public float maxFlashAlpha = 1.0f;
    public Color baseGlowColor = Color.yellow;
    public float glowIntensityMultiplier = 4.0f;

    [Header("近战参数配置")]
    [Tooltip("新版实时物理近战半径：以手上枕头为中心检测。调这个就会改变近战命中范围。")]
    public float meleeRadius = 1.0f;

    public int meleeDamage = 1;

    [Tooltip("玩家所在图层")]
    public LayerMask playerLayer;

    [Header("实时物理近战配置，无需动画事件")]
    [Tooltip("近战动画播放进度在百分之多少之间，枕头才具有杀伤力")]
    public float attackWindowStart = 0.15f;

    public float attackWindowEnd = 0.75f;

    [Header("编辑器预览配置")]
    public float previewGravityMultiplier = 4.5f;

    private LineRenderer aimArrow;
    private Pillow currentHeldPillow;
    private Pillow previousHeldPillow;

    private PlayerAnimationController animController;
    private Animator _animator;

    private bool _isSwingingLastFrame = false;
    private HashSet<int> _hitTargetsThisSwing = new HashSet<int>();

    private float currentFlashTimer = 0f;

    private Vector3 initialLocalForward;
    private Vector3 initialLocalRight;

    private void Awake()
    {
        animController = GetComponent<PlayerAnimationController>();
        _animator = GetComponent<Animator>() ?? GetComponentInParent<Animator>() ?? GetComponentInChildren<Animator>();

        initialLocalForward = transform.localRotation * Vector3.forward;
        initialLocalRight = transform.localRotation * Vector3.right;

        initialLocalForward.y = 0;
        initialLocalRight.y = 0;

        initialLocalForward.Normalize();
        initialLocalRight.Normalize();
    }

    private void OnEnable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerThrow += HandleThrow;
            EventManager.instance.OnPlayerMelee += HandleMelee;
            EventManager.instance.OnPlayerTarget += HandleTarget;
            EventManager.instance.OnPlayerAimHint += HandleAimHint;
        }
    }

    private void OnDisable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerThrow -= HandleThrow;
            EventManager.instance.OnPlayerMelee -= HandleMelee;
            EventManager.instance.OnPlayerTarget -= HandleTarget;
            EventManager.instance.OnPlayerAimHint -= HandleAimHint;
        }
    }

    private void Start()
    {
        aimArrow = GetComponent<LineRenderer>();

        aimArrow.startWidth = 0.5f;
        aimArrow.endWidth = 0.5f;
        aimArrow.useWorldSpace = true;
        aimArrow.enabled = false;
    }

    private void Update()
    {
        if (!isControl)
        {
            if (aimArrow != null && aimArrow.enabled)
                aimArrow.enabled = false;

            return;
        }

        currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

        // 捡起枕头时自动闪一下预测线
        if (currentHeldPillow != null && previousHeldPillow == null)
        {
            TriggerTrajectoryFlash(1.0f);
        }

        previousHeldPillow = currentHeldPillow;

        // 预测线显示逻辑
        if (currentHeldPillow != null)
        {
            if (currentFlashTimer > 0f)
            {
                currentFlashTimer -= Time.deltaTime;

                if (aimArrow != null && !aimArrow.enabled)
                    aimArrow.enabled = true;

                DrawParabolaTrajectory();
                ApplyFlashingEffect();
            }
            else
            {
                if (aimArrow != null && aimArrow.enabled)
                    aimArrow.enabled = false;
            }
        }
        else
        {
            currentFlashTimer = 0f;

            if (aimArrow != null && aimArrow.enabled)
                aimArrow.enabled = false;
        }

        // 实时物理近战判定
        HandleRealtimeMeleeCollision();
    }

    private void HandleAimHint(int broadcastId)
    {
        if (broadcastId != deviceId) return;

        currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

        if (currentHeldPillow != null)
        {
            TriggerTrajectoryFlash(0.5f);
        }
    }

    public void TriggerTrajectoryFlash(float duration)
    {
        currentFlashTimer = duration;
    }

    private void ApplyFlashingEffect()
    {
        if (aimArrow == null) return;

        float lerpFactor = (Mathf.Sin(Time.time * flashSpeed) + 1f) / 2f;
        float currentAlpha = Mathf.Lerp(minFlashAlpha, maxFlashAlpha, lerpFactor);
        float currentIntensity = Mathf.Lerp(1.0f, glowIntensityMultiplier, lerpFactor);

        Color hdrColor = new Color(
            baseGlowColor.r * currentIntensity,
            baseGlowColor.g * currentIntensity,
            baseGlowColor.b * currentIntensity,
            currentAlpha
        );

        aimArrow.startColor = hdrColor;
        aimArrow.endColor = hdrColor;
    }

    private void DrawParabolaTrajectory()
    {
        if (aimArrow == null || holdPoint == null) return;

        aimArrow.positionCount = lineSegmentCount;

        Vector3 startPos = holdPoint.position;

        Vector3 startingVelocity =
            transform.forward * throwSpeed * lineDistanceCorrection +
            Vector3.up * upForce * lineDistanceCorrection;

        Vector3 gravity = Physics.gravity;

        if (currentHeldPillow != null)
        {
            gravity = Physics.gravity * currentHeldPillow.gravityMultiplier;
        }

        for (int i = 0; i < lineSegmentCount; i++)
        {
            float t = i * timeBetweenPoints;

            Vector3 point =
                startPos +
                startingVelocity * t +
                0.5f * gravity * t * t;

            aimArrow.SetPosition(i, point);

            if (i > 0 && point.y < transform.position.y - 0.5f)
            {
                aimArrow.positionCount = i + 1;
                break;
            }
        }
    }

    private void HandleRealtimeMeleeCollision()
    {
        if (_animator == null || currentHeldPillow == null) return;

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Melee"))
        {
            if (!_isSwingingLastFrame)
            {
                _hitTargetsThisSwing.Clear();
                _isSwingingLastFrame = true;
            }

            float progress = stateInfo.normalizedTime % 1.0f;

            if (progress >= attackWindowStart && progress <= attackWindowEnd)
            {
                Vector3 pillowCurrentWorldPos = currentHeldPillow.transform.position;

                Collider[] hits = Physics.OverlapSphere(
                    pillowCurrentWorldPos,
                    meleeRadius,
                    playerLayer
                );

                foreach (var hit in hits)
                {
                    PlayerHealth targetHealth =
                        hit.GetComponent<PlayerHealth>() ??
                        hit.GetComponentInChildren<PlayerHealth>();

                    if (targetHealth != null && targetHealth.deviceId != this.deviceId)
                    {
                        if (!_hitTargetsThisSwing.Contains(targetHealth.deviceId))
                        {
                            targetHealth.lastAttackerId = this.deviceId;
                            targetHealth.TakeDamage(meleeDamage);

                            _hitTargetsThisSwing.Add(targetHealth.deviceId);

                            Debug.Log(
                                $"<color=lime>[物理轨迹命中]</color> 枕头实体真实擦到了玩家 {targetHealth.deviceId}！扣除 {meleeDamage} 点血量！"
                            );
                        }
                    }
                }
            }
        }
        else
        {
            _isSwingingLastFrame = false;
        }
    }

    private void HandleTarget(Vector2 aimInput, int broadcastId)
    {
        if (broadcastId != deviceId || currentHeldPillow == null) return;
        if (aimInput.sqrMagnitude < 0.01f) return;

        Vector3 targetLocalDir =
            initialLocalRight * aimInput.x +
            initialLocalForward * aimInput.y;

        targetLocalDir.y = 0;

        if (targetLocalDir.sqrMagnitude > 0.01f)
        {
            targetLocalDir.Normalize();
            transform.localRotation = Quaternion.LookRotation(targetLocalDir, Vector3.up);
        }
    }

    private void HandleThrow(int broadcastId)
    {
        if (broadcastId != deviceId) return;

        currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

        if (currentHeldPillow != null && animController != null)
        {
            animController.PlayThrowAnimation();
        }
    }

    public void ExecuteRealThrow()
    {
        currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

        if (currentHeldPillow != null)
        {
            ThrowPillowWithArc(currentHeldPillow);

            currentFlashTimer = 0f;

            if (aimArrow != null)
                aimArrow.enabled = false;
        }
    }

    private void HandleMelee(int broadcastId)
    {
        if (broadcastId != deviceId) return;

        currentHeldPillow = holdPoint != null ? holdPoint.GetComponentInChildren<Pillow>() : null;

        if (currentHeldPillow != null && animController != null)
        {
            animController.PlayMeleeAnimation();
        }
    }

    private void ThrowPillowWithArc(Pillow pillowScript)
    {
        Vector3 desiredVelocity =
            transform.forward * throwSpeed +
            Vector3.up * upForce;

        Vector3 adjustedDirection = desiredVelocity / pillowScript.throwForce;

        Collider playerCollider = GetComponentInParent<Collider>();

        if (playerCollider == null)
        {
            playerCollider = GetComponent<Collider>();
        }

        pillowScript.Throw(adjustedDirection, deviceId, playerCollider, transform);

        IPillowEffect[] allEffects = pillowScript.GetComponents<IPillowEffect>();

        Debug.Log($"[ArcAimThrow] 扔出枕头 '{pillowScript.name}', 特效数量={allEffects.Length}");

        foreach (var effect in allEffects)
        {
            Debug.Log($"[ArcAimThrow] → 触发 {effect.GetType().Name}.OnThrow()");
            effect.OnThrow(pillowScript);
        }

        if (allEffects.Length == 0)
        {
            Debug.LogWarning("[ArcAimThrow] ⚠ 这个枕头没有任何 IPillowEffect 组件！拖尾不会生成！");
        }

        currentHeldPillow = null;
        previousHeldPillow = null;
    }

    private void OnDrawGizmos()
    {
        // ==================【实时显示近战检测范围：红圈】==================
        Gizmos.color = Color.red;

        Transform gizmoCenter = null;

        // 运行时：优先用当前手上的枕头
        if (Application.isPlaying && currentHeldPillow != null)
        {
            gizmoCenter = currentHeldPillow.transform;
        }
        // 非运行时或当前没缓存到枕头：尝试从 holdPoint 下面找 Pillow
        else if (holdPoint != null)
        {
            Pillow previewPillow = holdPoint.GetComponentInChildren<Pillow>();

            if (previewPillow != null)
            {
                gizmoCenter = previewPillow.transform;
            }
            else
            {
                gizmoCenter = holdPoint;
            }
        }

        if (gizmoCenter != null)
        {
            Gizmos.DrawWireSphere(gizmoCenter.position, meleeRadius);
        }

        // ==================【抛物线预览：黄线】==================
        if (holdPoint != null)
        {
            Gizmos.color = Color.yellow;

            Vector3 startPos = holdPoint.position;

            Vector3 startingVelocity =
                transform.forward * throwSpeed * lineDistanceCorrection +
                Vector3.up * upForce * lineDistanceCorrection;

            float gMultiplier = previewGravityMultiplier;

            if (Application.isPlaying && currentHeldPillow != null)
            {
                gMultiplier = currentHeldPillow.gravityMultiplier;
            }

            Vector3 gravity = Physics.gravity * gMultiplier;

            Vector3 previousPoint = startPos;

            for (int i = 1; i <= lineSegmentCount; i++)
            {
                float t = i * timeBetweenPoints;

                Vector3 point =
                    startPos +
                    startingVelocity * t +
                    0.5f * gravity * t * t;

                Gizmos.DrawLine(previousPoint, point);
                previousPoint = point;

                if (point.y < transform.position.y - 0.5f)
                    break;
            }
        }
    }
}
