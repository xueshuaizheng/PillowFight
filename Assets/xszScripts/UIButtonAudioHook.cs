using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonAudioHook : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private Button button;

    private float lastMoveSoundTime = -999f;
    private const float MoveSoundCooldown = 0.08f;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
            button.onClick.AddListener(PlayClickSound);
        }
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PlayMoveSound();
    }

    public void OnSelect(BaseEventData eventData)
    {
        PlayMoveSound();
    }

    private void PlayMoveSound()
    {
        if (Time.unscaledTime - lastMoveSoundTime < MoveSoundCooldown)
        {
            return;
        }

        lastMoveSoundTime = Time.unscaledTime;

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayButtonMove();
        }
    }

    private void PlayClickSound()
    {
        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayButtonClick();
        }
    }
}