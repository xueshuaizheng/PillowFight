using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("动感砸落设置")]
    [SerializeField] private float initialDownwardSpeed = 5f; 
    [SerializeField] private float gravity = 45f;             
    [SerializeField] private float windInertia = 5f;          

    [Header("高度与防穿透设置")]
    [SerializeField] private float targetFloorY = 1.3f;      // 你的小岛实际 Y 轴高度
    [SerializeField] private float fireballRadius = 1.5f;     // 火球自身的半径（或拉长后的高度）

    [Header("联动预制体")]
    [SerializeField] private GameObject fireZonePrefab;    
    [SerializeField] private GameObject explosionVFXPrefab; 
    
    private Vector3 _targetPosition;
    private bool _hasTarget = false;
    private float _currentVerticalSpeed;

    public void SetTarget(Vector3 target) 
    { 
        _targetPosition = target; 
        _hasTarget = true; 
        _currentVerticalSpeed = initialDownwardSpeed;
        transform.LookAt(_targetPosition);
    }

    private void Update()
    {
        if (!_hasTarget) return;

        // 1. 模拟越来越快的重力下坠
        _currentVerticalSpeed += gravity * Time.deltaTime;
        
        // 2. 垂直向下压，水平向目标收拢
        transform.position += Vector3.down * _currentVerticalSpeed * Time.deltaTime;
        Vector3 horizontalTarget = new Vector3(_targetPosition.x, transform.position.y, _targetPosition.z);
        transform.position = Vector3.MoveTowards(transform.position, horizontalTarget, windInertia * Time.deltaTime);

        // ==========================================
        // 【核心修改：防陷入判定】
        // 不等中心点跌破 1.3，只要火球的“底部”（Y 轴减去半径）碰到了地面，就立刻触发爆炸！
        // ==========================================
        float fireballBottomY = transform.position.y - fireballRadius;

        if (fireballBottomY <= targetFloorY || transform.position.y <= targetFloorY) 
        {
            Explode();
        }
    }

    private void Explode()
    {
        _hasTarget = false;

        // 【视觉欺骗 1】在触发爆炸的这一瞬间，立刻把火球的隐藏或者缩放设为 0
        // 这样即使这一帧有零点几毫秒的穿透，玩家眼里球也已经瞬间“蒸发”了，绝不会看到它陷进泥土里
        transform.localScale = Vector3.zero; 

        // 1. 播放爆炸瞬间特效（精准生成在小岛表面）
        if (explosionVFXPrefab != null) 
        {
            Destroy(Instantiate(explosionVFXPrefab, _targetPosition, Quaternion.identity), 1.5f);
        }

        // 2. 在地面上生成一摊火 (往上微调 0.05f 绝对防止它埋进地面模型里，避免贴图闪烁)
        if (fireZonePrefab != null) 
        {
            Vector3 spawnFloorPos = new Vector3(_targetPosition.x, targetFloorY + 0.05f, _targetPosition.z); 
            Instantiate(fireZonePrefab, spawnFloorPos, Quaternion.identity);
        }

        // 3. 彻底销毁
        Destroy(gameObject);
    }
}