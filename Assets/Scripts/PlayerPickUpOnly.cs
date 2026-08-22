using UnityEngine;

public class PlayerPickUpOnly : MonoBehaviour
{
    [Header("拾取设置")]
    public Transform holdPosition;
    public float pickUpRange = 3f;

    [Header("多人过滤")]
    public int deviceId = -1;

    private Pillow targetPillow;
    private PlayerAnimationController animController;

    private void Awake()
    {
        animController = GetComponent<PlayerAnimationController>();
    }

    private void OnEnable()
    {
        if (EventManager.instance != null)
            EventManager.instance.OnPlayerPickForPlayer += HandlePickUpForPlayer;
    }

    private void OnDisable()
    {
        if (EventManager.instance != null)
            EventManager.instance.OnPlayerPickForPlayer -= HandlePickUpForPlayer;
    }

    void Update()
    {
        if (!IsHoldingPillow())
            CheckPickablePillow();
        else
            targetPillow = null;
    }

    // 【修改点】：加上 public，允许 PlayerMove 来查询是否拿着枕头
    public bool IsHoldingPillow()
    {
        if (holdPosition == null) return false;
        return holdPosition.GetComponentInChildren<Pillow>() != null;
    }

    void CheckPickablePillow()
    {
        targetPillow = null;
        Collider[] colliders = Physics.OverlapSphere(transform.position, pickUpRange);

        foreach (var col in colliders)
        {
            // 使用 GetComponentInParent 防止枕头的 Collider 挂在子物体上
            Pillow pillow = col.GetComponentInParent<Pillow>();
            if (pillow != null && !pillow.isHeld)
            {
                targetPillow = pillow;
                break;
            }
        }
    }

    void HandlePickUpForPlayer(int broadcastId)
    {
        // 只有当前角色触发时才打印，防止控制台被多个角色的判断刷屏
        if (broadcastId == deviceId)
        {
            if (holdPosition == null)
            {
                Debug.LogError($"【玩家 {deviceId}】拾取失败：没有设置 Hold Position！");
                return;
            }

            if (IsHoldingPillow())
            {
                Debug.Log($"【玩家 {deviceId}】拾取失败：手里已经有枕头了！");
                return;
            }

            CheckPickablePillow();

            if (targetPillow == null)
            {
                Debug.Log($"【玩家 {deviceId}】拾取失败：范围内没有可拾取的枕头！");
                return;
            }

            // 执行拾取
            targetPillow.PickUp(holdPosition);
            targetPillow = null;

            // 成功拾取后播放动画
            Debug.Log($"【动画测试】准备播放拾取动画。当前 animController 是否为空: {animController == null}");

            if (animController != null)
            {
                Debug.Log("【动画测试】成功调用 PlayPickAnimation！");
                animController.PlayPickAnimation();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickUpRange);
    }
}