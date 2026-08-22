using UnityEngine;
using System.Collections;

public class FreezeEffect : MonoBehaviour, IPillowEffect
{
    [Header("Freeze Settings")]
    public float freezeDuration = 3f;
    public GameObject freezeVFXPrefab;          // ice wrap VFX on hit

    [Header("Snow Trail (follows pillow in flight)")]
    public GameObject snowTrailPrefab;           // SnowParticleSystem prefab
    public Material snowTrailMaterial;           // New Material -> snow.png

    private GameObject _activeTrail;

    private void Awake()
    {
        if (freezeVFXPrefab == null)
            freezeVFXPrefab = Resources.Load<GameObject>("ice");
    }

    public void OnThrow(Pillow pillow)
    {
        Debug.Log($"[FreezeEffect] OnThrow 被调用, snowTrailPrefab={((snowTrailPrefab != null) ? snowTrailPrefab.name : "NULL ❌")}");
        if (snowTrailPrefab != null)
        {
            _activeTrail = Instantiate(snowTrailPrefab, pillow.transform.position, Quaternion.identity);
            Debug.Log($"[FreezeEffect] ✅ 生成雪花拖尾: {_activeTrail.name} at {_activeTrail.transform.position}");

            CuteSmokeTrail trail = _activeTrail.GetComponent<CuteSmokeTrail>();
            if (trail == null)
                trail = _activeTrail.AddComponent<CuteSmokeTrail>();

            trail.targetToFollow = pillow.transform;
            if (snowTrailMaterial != null)
            {
                ParticleSystemRenderer psr = _activeTrail.GetComponent<ParticleSystemRenderer>();
                if (psr != null && snowTrailMaterial.mainTexture != null)
                    psr.material.mainTexture = snowTrailMaterial.mainTexture;
            }
            trail.StartTrail();
            Debug.Log($"[FreezeEffect] 拖尾已启动, isPlaying=true, following={pillow.transform.name}");

            // 注冊到枕头，落地/命中时自动停止
            pillow.activeTrailEffect = _activeTrail;
        }
        else
        {
            Debug.LogError("[FreezeEffect] ❌ snowTrailPrefab 为 null！无法生成雪花拖尾！");
        }
    }

    public void OnHit(GameObject target)
    {
        PlayerController player = target.GetComponentInParent<PlayerController>();
        if (player != null && !player.isFrozen)
        {
            if (freezeVFXPrefab != null)
            {
                GameObject vfx = Instantiate(freezeVFXPrefab, target.transform);
                vfx.transform.localPosition = Vector3.zero;
                player.freezeVFX = vfx;

                IceWrap iceWrap = vfx.GetComponent<IceWrap>();
                if (iceWrap != null) iceWrap.Appear();
            }

            player.Freeze(freezeDuration);
        }
    }
}