using System.Reflection;
using UnityEngine;

public class PlayerAudioHook : MonoBehaviour
{
    private LobbyPlayer lobbyPlayer;
    private PlayerHealth playerHealth;

    private FieldInfo currentHeartsField;

    private bool readyStateInitialized = false;
    private bool lastReadyState = false;

    private bool healthInitialized = false;
    private int lastHearts = -1;

    private float lastConfirmTime = -999f;
    private const float ConfirmCooldown = 0.08f;

    private void Awake()
    {
        lobbyPlayer = GetComponent<LobbyPlayer>();
        playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            currentHeartsField = typeof(PlayerHealth).GetField(
                "currentHearts",
                BindingFlags.Instance | BindingFlags.NonPublic
            );
        }
    }

    private void Start()
    {
        CheckReadySound(true);
        InitializeHealthState();
    }

    private void Update()
    {
        CheckReadySound(false);
        CheckHealthSound();
    }

    private void CheckReadySound(bool playIfAlreadyReady)
    {
        if (lobbyPlayer == null) return;

        bool currentReady = lobbyPlayer.isReady;

        if (!readyStateInitialized)
        {
            readyStateInitialized = true;
            lastReadyState = currentReady;

            if (playIfAlreadyReady && currentReady)
            {
                PlayConfirmOnce();
            }

            return;
        }

        if (!lastReadyState && currentReady)
        {
            PlayConfirmOnce();
        }

        lastReadyState = currentReady;
    }

    private void PlayConfirmOnce()
    {
        if (Time.unscaledTime - lastConfirmTime < ConfirmCooldown)
        {
            return;
        }

        lastConfirmTime = Time.unscaledTime;

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayConfirmRole();
        }
    }

    private void InitializeHealthState()
    {
        if (playerHealth == null || currentHeartsField == null) return;

        object value = currentHeartsField.GetValue(playerHealth);

        if (value is int hearts)
        {
            lastHearts = hearts;
            healthInitialized = true;
        }
    }

    private void CheckHealthSound()
    {
        if (playerHealth == null || currentHeartsField == null) return;

        object value = currentHeartsField.GetValue(playerHealth);

        if (!(value is int currentHearts)) return;

        if (!healthInitialized)
        {
            lastHearts = currentHearts;
            healthInitialized = true;
            return;
        }

        if (currentHearts < lastHearts)
        {
            if (currentHearts <= 0)
            {
                if (GameAudioManager.Instance != null)
                {
                    GameAudioManager.Instance.PlayDeath();
                }
            }
            else
            {
                if (GameAudioManager.Instance != null)
                {
                    GameAudioManager.Instance.PlayHit();
                }
            }
        }

        lastHearts = currentHearts;
    }
}