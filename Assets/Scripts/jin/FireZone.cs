using UnityEngine;

public class FireZone : MonoBehaviour
{
    [Header("核心配置")]
    [SerializeField] private float zoneDuration = 6f; // 地面火留存 6 秒
    [SerializeField] private float burnDuration = 3f; // 玩家引火上身 3 秒

    [Header("无刚体雷达扫描配置")]
    [Tooltip("扫描盒子的半长宽高，建议比火摊模型稍微大一圈")]
    [SerializeField] private Vector3 checkHalfExtents = new Vector3(1.5f, 0.5f, 1.5f); 
    [Tooltip("只检测玩家所在的 Layer，极大地节省性能")]
    [SerializeField] private LayerMask playerLayer; 
    private float _checkInterval = 0.1f; // 每 0.1 秒扫一次，不用每帧都扫
    private float _timer;

    [Header("Game Feel: 踩踏物理反馈")]
    [Tooltip("玩家踩上火摊瞬间的火星迸发特效")]
    [SerializeField] private GameObject stepSparksVFX; 

    private void Start() => Destroy(gameObject, zoneDuration);

    private void Update()
    {
        _timer += Time.deltaTime;
        // 定期扫描，而不是用物理引擎的触发器
        if (_timer >= _checkInterval)
        {
            _timer = 0f;
            ScanForPlayers();
        }
    }

    private void ScanForPlayers()
    {
        // 核心：在火摊中心画一个隐形的盒子，抓取里面所有的碰撞体（不需要刚体）
        Collider[] hits = Physics.OverlapBox(transform.position, checkHalfExtents, transform.rotation, playerLayer);
        
        foreach (Collider hit in hits)
        {
            PlayerHealth health = hit.GetComponent<PlayerHealth>() ?? 
                                 hit.GetComponentInParent<PlayerHealth>() ?? 
                                 hit.GetComponentInChildren<PlayerHealth>();

            if (health != null)
            {
                PlayerBurningState burning = health.GetComponent<PlayerBurningState>();
                
                // 如果是“刚刚踩进来”（身上还没挂燃烧状态）
                if (burning == null)
                {
                    burning = health.gameObject.AddComponent<PlayerBurningState>();
                    burning.ApplyBurning(burnDuration, health);
                    
                    // ==========================================
                    // 制造“踩踏上去”的 Game Feel
                    // ==========================================
                    TriggerStepFeedback(hit);
                    
                    Debug.Log($"[雷达扫描] 成功捕获玩家 {health.gameObject.name}，触发踩踏反馈并点燃！");
                }
                else
                {
                    // 如果已经在火里了，只刷新持续时间，不重复触发踩踏特效
                    burning.ApplyBurning(burnDuration, health);
                }
            }
        }
    }

    private void TriggerStepFeedback(Collider playerCollider)
    {
        // 1. 视觉反馈：在玩家脚底（最近的接触点）生成火星迸发
        if (stepSparksVFX != null)
        {
            // 获取玩家碰撞体上距离火摊中心最近的点（通常是脚底）
            Vector3 stepPoint = playerCollider.ClosestPoint(transform.position);
            
            // 稍微抬高一点点防止特效埋在地下
            stepPoint.y += 0.1f; 
            
            GameObject sparks = Instantiate(stepSparksVFX, stepPoint, Quaternion.identity);
            Destroy(sparks, 1.5f); // 假设特效1.5秒后销毁
        }

        // 2. 听觉反馈 (如果有音效组件的话)
        // AudioSource.PlayClipAtPoint(sizzleSound, transform.position);

        // 3. 可以在这里向玩家的移动脚本发送一个“微弱的阻力或滞空”信号
        // 比如： playerCollider.GetComponent<PlayerMovement>().ApplySlowdown(0.8f, 0.5f);
    }

    // 调试辅助：在 Scene 窗口里画出一个红色的半透明方块，方便你调整扫描范围
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.2f, 0f, 0.4f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawCube(Vector3.zero, checkHalfExtents * 2); // DrawCube 接收的是全尺寸，所以要 * 2
    }
}