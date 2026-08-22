using UnityEngine;

public class TrailFollower : MonoBehaviour
{
    public Transform targetToFollow;
    public TrailRenderer trail;

    void Awake()
    {
        // 在 AddComponent 时立即初始化，不等 Start
        if (trail == null)
            trail = GetComponent<TrailRenderer>();
    }

    void Start()
    {
        if (trail == null)
            trail = GetComponent<TrailRenderer>();

        if (trail != null) trail.enabled = false;
    }

    void Update()
    {
        // 懒初始化：兜底
        if (trail == null)
            trail = GetComponent<TrailRenderer>();

        if (targetToFollow != null)
        {
            transform.position = targetToFollow.position;
        }
        else if (trail != null && trail.enabled)
        {
            // 目标丢失，停止拖尾让残留线条自然消散
            trail.enabled = false;
            Destroy(gameObject, trail.time + 0.5f);
        }
    }

    public void ActivateTrail()
    {
        if (trail == null)
            trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.Clear();
            trail.enabled = true;
        }
    }

    public void DeactivateTrail()
    {
        if (trail == null)
            trail = GetComponent<TrailRenderer>();
        if (trail != null) trail.enabled = false;
    }

    /// <summary>
    /// 断开跟随目标，拖尾会自然消散后自毁
    /// </summary>
    public void DetachAndFadeOut()
    {
        if (trail == null)
            trail = GetComponent<TrailRenderer>();

        if (trail != null && trail.enabled)
        {
            trail.enabled = false;
            Destroy(gameObject, trail.time + 0.5f);
        }
        else
        {
            Destroy(gameObject);
        }
        targetToFollow = null;
    }
}