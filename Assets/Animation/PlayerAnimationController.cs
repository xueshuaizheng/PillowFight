using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("=== 组件引用 ===")]
    [Tooltip("如果移动脚本在父物体上，这里不用拖，代码会自动找")]
    public PlayerMove playerMove;

    [Header("=== 特效引用 ===")]
    [Tooltip("把做好的扬尘 Particle System 拖入这里")]
    public ParticleSystem runDustVFX;

    // 动画参数名称
    private const string PARAM_IS_MOVING = "IsMoving";
    private const string PARAM_IS_RUNNING = "IsRunning";
    private const string PARAM_IS_BRAKING = "IsBraking";
    private const string PARAM_PICK = "Pick";
    private const string PARAM_THROW = "Throw";
    private const string PARAM_MELEE = "Melee";
    private const string PARAM_HIT = "Hit";
    private const string PARAM_FIRE_HIT = "FireHit";

    private Animator _anim;
    private bool _wasRunning = false;

    private void Awake()
    {
        _anim = GetComponent<Animator>();

        if (runDustVFX != null)
        {
            runDustVFX.Stop();
        }
    }

    private void Start()
    {
        if (playerMove == null)
        {
            playerMove = GetComponentInParent<PlayerMove>();
        }
    }

    private void Update()
    {
        UpdateMoveAnimation();
    }

    void UpdateMoveAnimation()
    {
        if (playerMove == null || _anim == null) return;

        bool isMoving = playerMove.IsMoving;
        bool isRunning = playerMove.IsRunning;
        bool isBraking = playerMove.IsBraking;

        _anim.SetBool(PARAM_IS_MOVING, isMoving);
        _anim.SetBool(PARAM_IS_RUNNING, isRunning);
        _anim.SetBool(PARAM_IS_BRAKING, isBraking);

        if (runDustVFX != null)
        {
            if (isRunning && !_wasRunning)
            {
                runDustVFX.Play();
            }
            else if (!isRunning && _wasRunning)
            {
                runDustVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        _wasRunning = isRunning;
    }

    public void PlayPickAnimation()
    {
        if (_anim != null) _anim.SetTrigger(PARAM_PICK);
    }

    public void PlayThrowAnimation()
    {
        if (_anim != null) _anim.SetTrigger(PARAM_THROW);
    }

    public void PlayMeleeAnimation()
    {
        if (_anim != null) _anim.SetTrigger(PARAM_MELEE);
    }

    public void PlayHitAnimation()
    {
        if (_anim != null)
        {
            _anim.SetBool(PARAM_IS_MOVING, false);
            _anim.SetBool(PARAM_IS_RUNNING, false);
            _anim.SetBool(PARAM_IS_BRAKING, false);
            _anim.SetTrigger(PARAM_HIT);

            if (runDustVFX != null && runDustVFX.isPlaying)
            {
                runDustVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _wasRunning = false;
            }
        }
    }

    public void PlayFireHitAnimation()
    {
        if (_anim != null)
        {
            _anim.SetBool(PARAM_IS_MOVING, false);
            _anim.SetBool(PARAM_IS_RUNNING, false);
            _anim.SetBool(PARAM_IS_BRAKING, false);
            _anim.SetTrigger(PARAM_FIRE_HIT);

            if (runDustVFX != null && runDustVFX.isPlaying)
            {
                runDustVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _wasRunning = false;
            }
        }
    }

    // ==================【状态安全锁】：针对Y键抛出动画的物理延迟释放==================
    public void ExecutePillowReleaseEvent()
    {
        if (_anim != null)
        {
            AnimatorStateInfo stateInfo = _anim.GetCurrentAnimatorStateInfo(0);

            // 🛑 【安全锁判定】：如果当前动画状态的英文名字不是 "Throw"（也就是你正在近战挥舞）
            // 直接 return 拦截，近战时手里的枕头绝对稳稳粘在手心里，不会飞散出去！
            if (!stateInfo.IsName("Throw"))
            {
                return;
            }
        }

        ArcAimThrow throwScript = GetComponent<ArcAimThrow>() ?? GetComponentInChildren<ArcAimThrow>();
        if (throwScript != null)
        {
            throwScript.ExecuteRealThrow();
        }
    }
}