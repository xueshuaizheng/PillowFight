using UnityEngine;

public class CuteSmokeTrail : MonoBehaviour
{
    [Tooltip("拖入枕头物体（或被投掷物）")]
    public Transform targetToFollow;

    [Header("材质覆写")]
    [Tooltip("可选：运行时替换粒子材质（如雪花/烟雾贴图）")]
    public Material overrideMaterial;

    private ParticleSystem smokeParticles;
    private ParticleSystemRenderer _renderer;
    private bool isPlaying = false;

    void Awake()
    {
        smokeParticles = GetComponent<ParticleSystem>();
        _renderer = GetComponent<ParticleSystemRenderer>();

        if (smokeParticles != null)
            smokeParticles.Stop();  // 初始不发射

        // 运行时替换材质
        if (overrideMaterial != null && _renderer != null)
            _renderer.material = overrideMaterial;
    }

    void Update()
    {
        if (isPlaying && targetToFollow != null)
        {
            // 每帧跟随目标位置
            transform.position = targetToFollow.position;
        }
        else if (isPlaying && targetToFollow == null)
        {
            // 目标丢失（枕头被销毁），停止发射让残留粒子自然消散
            StopTrailAndFade();
        }
    }

    public void StartTrail()
    {
        if (smokeParticles != null)
        {
            isPlaying = true;
            smokeParticles.Play();
            Debug.Log($"[CuteSmokeTrail] ✅ 粒子系统已启动: {gameObject.name}, isEmitting={smokeParticles.isEmitting}, particleCount={smokeParticles.particleCount}");
        }
        else
        {
            Debug.LogError($"[CuteSmokeTrail] ❌ 没有 ParticleSystem 组件！GameObject={gameObject.name}");
        }
    }

    public void StopTrail()
    {
        if (smokeParticles != null)
        {
            isPlaying = false;
            smokeParticles.Stop();
        }
    }

    /// <summary>
    /// 停止发射粒子，让已有粒子自然消散后自动销毁 GameObject
    /// </summary>
    public void StopTrailAndFade()
    {
        if (smokeParticles != null && isPlaying)
        {
            isPlaying = false;
            smokeParticles.Stop(); // 停止发射新粒子
            // 等粒子生命周期结束再销毁
            float lifetime = smokeParticles.main.startLifetime.constant;
            Destroy(gameObject, lifetime + 0.5f);
        }
    }
}