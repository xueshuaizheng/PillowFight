using System.Collections;
using UnityEngine;

public class PlayerBurningState : MonoBehaviour
{
    private float _burnTimer = 0f;
    private bool _isBurning = false;
    private PlayerHealth _playerHealth;
    private GameObject _currentVFXInstance;

    public void ApplyBurning(float duration, PlayerHealth health)
    {
        _playerHealth = health;
        if (_isBurning)
        {
            _burnTimer = duration; // 踩到新火刷新持续时间
            return;
        }
        _burnTimer = duration;
        StartCoroutine(BurningRoutine());
    }

    private IEnumerator BurningRoutine()
    {
        _isBurning = true;

        // 1. 触发扣血逻辑与受伤动画
        if (_playerHealth != null)
        {
            _playerHealth.lastAttackerId = -2; // -2 代表被环境火焰烧死

            // 【核心修改点】：传入 true，代表此伤害属于火焰类型，让其触发 FireHit 动画
            _playerHealth.TakeDamage(1, true);
        }

        // 2. 动态加载并生成引火特效（跟随手柄玩家移动）
        // 【注意】请把引火特效预制体放在 Assets/Resources/ 目录下，名字叫 PlayerFireVFX
        GameObject vfxPrefab = Resources.Load<GameObject>("PlayerFireVFX");
        if (vfxPrefab != null)
        {
            _currentVFXInstance = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
            _currentVFXInstance.transform.SetParent(transform); // 成为玩家的子物体跟着跑
        }

        // 3. 烧伤倒计时
        while (_burnTimer > 0f)
        {
            _burnTimer -= Time.deltaTime;
            yield return null;
        }

        // 4. 灭火清理
        if (_currentVFXInstance != null)
        {
            var ps = _currentVFXInstance.GetComponent<ParticleSystem>();
            if (ps != null) { ps.Stop(); Destroy(_currentVFXInstance, 1f); }
            else Destroy(_currentVFXInstance);
        }

        _isBurning = false;
        Destroy(this); // 状态功成身退，从玩家身上销毁自己
    }
}