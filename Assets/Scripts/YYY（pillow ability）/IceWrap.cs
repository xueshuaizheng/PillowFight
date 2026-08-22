using UnityEngine;
using System.Collections;

public class IceWrap : MonoBehaviour
{
    public float appearDuration = 0.2f;
    public float disappearDuration = 0.2f;

    private Coroutine _routine;
    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void Appear()
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(ScaleRoutine(0f, 1f, appearDuration, false));
    }

    public void Disappear()
    {
        if (_routine != null) StopCoroutine(_routine);
        float currentRatio = transform.localScale.x / _originalScale.x;
        _routine = StartCoroutine(ScaleRoutine(currentRatio, 0f, disappearDuration, true));
    }

    private IEnumerator ScaleRoutine(float from, float to, float duration, bool destroyAfter)
    {
        transform.localScale = _originalScale * from;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = Mathf.Lerp(from, to, t);
            transform.localScale = _originalScale * scale;
            yield return null;
        }

        transform.localScale = _originalScale * to;

        if (destroyAfter)
            Destroy(gameObject);
    }
}
