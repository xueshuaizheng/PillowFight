using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance { get; private set; }

    [Header("音乐")]
    [Tooltip("普通场景音乐，例如 MainMenuScene、LobbyScene、LevelScene。")]
    public AudioClip backgroundMusic;

    [Tooltip("中间结算音乐，例如 RoundSummaryScene。")]
    public AudioClip resultMusic;

    [Tooltip("最终结算音乐，例如 EndScene。把新的最终结算音乐拖到这里。")]
    public AudioClip finalResultMusic;

    [Tooltip("这些场景播放中间结算音乐。你的项目里中间结算是 RoundSummaryScene。")]
    public string[] resultMusicSceneNames = { "RoundSummaryScene" };

    [Tooltip("这些场景播放最终结算音乐。你的项目里最终结算是 EndScene。")]
    public string[] finalResultMusicSceneNames = { "EndScene" };

    [Header("UI 音效")]
    public AudioClip buttonMoveClip;
    public AudioClip buttonClickClip;
    public AudioClip confirmRoleClip;

    [Header("局内音效")]
    public AudioClip pickupPillowClip;
    public AudioClip[] throwPillowClips;

    [Tooltip("扇枕头时播放的音效。这里可以拖“扔出枕头”的音效。")]
    public AudioClip meleePillowClip;

    [Tooltip("按出喷漆圆盘时播放的音效。这里可以拖“移动到按钮”的音效。")]
    public AudioClip sprayMenuClip;

    [Tooltip("喷漆真正喷出时播放的音效。把下载好的喷漆音效拖到这里。")]
    public AudioClip sprayClip;

    public AudioClip hitClip;
    public AudioClip deathClip;

    [Header("音量")]
    [Range(0f, 1f)] public float musicVolume = 0.45f;
    [Range(0f, 1f)] public float sfxVolume = 0.9f;

    [Header("防止连续重复播放")]
    public float throwCooldown = 0.08f;
    public float pickupCooldown = 0.08f;
    public float meleeCooldown = 0.08f;
    public float sprayMenuCooldown = 0.08f;
    public float sprayCooldown = 0.08f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private EventManager boundEventManager;

    private readonly Dictionary<int, bool> lastHoldingByDevice = new Dictionary<int, bool>();
    private readonly Dictionary<int, float> lastThrowPlayTime = new Dictionary<int, float>();
    private readonly Dictionary<int, float> lastPickupPlayTime = new Dictionary<int, float>();
    private readonly Dictionary<int, float> lastMeleePlayTime = new Dictionary<int, float>();
    private readonly Dictionary<int, float> lastSprayMenuPlayTime = new Dictionary<int, float>();
    private readonly Dictionary<int, float> lastSprayPlayTime = new Dictionary<int, float>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        PreloadAssignedAudioClips();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(InstallHooksForever());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindEventManager();
    }

    private void Start()
    {
        PreloadAssignedAudioClips();
        ApplyMusicForScene(SceneManager.GetActiveScene().name);
        InstallHooksNow();
    }

    private void Update()
    {
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        EnsureEventManagerBinding();
        RefreshHoldingCache();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PreloadAssignedAudioClips();
        ApplyMusicForScene(scene.name);
        InstallHooksNow();
        RefreshHoldingCache();
    }

    private IEnumerator InstallHooksForever()
    {
        while (true)
        {
            InstallHooksNow();
            EnsureEventManagerBinding();
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    private void InstallHooksNow()
    {
        InstallButtonHooks();
        InstallPlayerHooks();
    }

    private void InstallButtonHooks()
    {
        Selectable[] selectables = FindObjectsOfType<Selectable>(true);

        foreach (Selectable selectable in selectables)
        {
            if (selectable == null) continue;

            if (selectable.GetComponent<UIButtonAudioHook>() == null)
            {
                selectable.gameObject.AddComponent<UIButtonAudioHook>();
            }
        }
    }

    private void InstallPlayerHooks()
    {
        LobbyPlayer[] lobbyPlayers = FindObjectsOfType<LobbyPlayer>(true);

        foreach (LobbyPlayer player in lobbyPlayers)
        {
            if (player == null) continue;

            if (player.GetComponent<PlayerAudioHook>() == null)
            {
                player.gameObject.AddComponent<PlayerAudioHook>();
            }
        }

        PlayerHealth[] healthObjects = FindObjectsOfType<PlayerHealth>(true);

        foreach (PlayerHealth health in healthObjects)
        {
            if (health == null) continue;

            if (health.GetComponent<PlayerAudioHook>() == null)
            {
                health.gameObject.AddComponent<PlayerAudioHook>();
            }
        }
    }

    private void EnsureEventManagerBinding()
    {
        EventManager current = EventManager.instance;

        if (current == null) return;
        if (boundEventManager == current) return;

        UnbindEventManager();

        boundEventManager = current;
        boundEventManager.OnPlayerThrow += HandlePlayerThrowInput;
        boundEventManager.OnPlayerMelee += HandlePlayerMeleeInput;
        boundEventManager.OnPlayerPickForPlayer += HandlePlayerPickInput;
        boundEventManager.OnPlayerSprayMenu += HandlePlayerSprayMenuInput;
    }

    private void UnbindEventManager()
    {
        if (boundEventManager == null) return;

        boundEventManager.OnPlayerThrow -= HandlePlayerThrowInput;
        boundEventManager.OnPlayerMelee -= HandlePlayerMeleeInput;
        boundEventManager.OnPlayerPickForPlayer -= HandlePlayerPickInput;
        boundEventManager.OnPlayerSprayMenu -= HandlePlayerSprayMenuInput;
        boundEventManager = null;
    }

    private void HandlePlayerThrowInput(int deviceId)
    {
        if (!WasDeviceHoldingPillow(deviceId)) return;

        if (!CanPlayDeviceSound(lastThrowPlayTime, deviceId, throwCooldown)) return;

        PlayThrowPillow();
    }

    private void HandlePlayerMeleeInput(int deviceId)
    {
        // 扇枕头只有手里有枕头时才成立，避免空手按键也播放音效。
        if (!IsDeviceHoldingPillow(deviceId)) return;

        if (!CanPlayDeviceSound(lastMeleePlayTime, deviceId, meleeCooldown)) return;

        PlayMeleePillow();
    }

    private void HandlePlayerSprayMenuInput(bool isOpen, int deviceId)
    {
        if (isOpen)
        {
            // 按出喷漆圆盘时播放额外配置的 Spray Menu Clip。
            if (!CanPlayDeviceSound(lastSprayMenuPlayTime, deviceId, sprayMenuCooldown)) return;

            PlaySprayMenu();
        }
        else
        {
            // 松开/关闭喷漆圆盘时，播放真正喷漆音效。
            if (!CanPlayDeviceSound(lastSprayPlayTime, deviceId, sprayCooldown)) return;

            PlaySpray();
        }
    }

    private void HandlePlayerPickInput(int deviceId)
    {
        if (WasDeviceHoldingPillow(deviceId)) return;

        if (TryPlayPickupIfSucceeded(deviceId)) return;

        StartCoroutine(PlayPickupIfSucceededNextFrame(deviceId));
    }

    private IEnumerator PlayPickupIfSucceededNextFrame(int deviceId)
    {
        yield return null;
        TryPlayPickupIfSucceeded(deviceId);
    }

    private bool TryPlayPickupIfSucceeded(int deviceId)
    {
        if (!IsDeviceHoldingPillow(deviceId)) return false;

        if (!CanPlayDeviceSound(lastPickupPlayTime, deviceId, pickupCooldown))
        {
            return true;
        }

        PlayOneShot(pickupPillowClip);
        RefreshHoldingCache();

        return true;
    }

    private bool CanPlayDeviceSound(Dictionary<int, float> lastPlayTimes, int deviceId, float cooldown)
    {
        float now = Time.unscaledTime;

        if (lastPlayTimes.TryGetValue(deviceId, out float lastTime) && now - lastTime < cooldown)
        {
            return false;
        }

        lastPlayTimes[deviceId] = now;
        return true;
    }

    private bool WasDeviceHoldingPillow(int deviceId)
    {
        return lastHoldingByDevice.TryGetValue(deviceId, out bool holding) && holding;
    }

    private bool IsDeviceHoldingPillow(int deviceId)
    {
        PlayerPickUpOnly[] pickupScripts = FindObjectsOfType<PlayerPickUpOnly>(true);

        foreach (PlayerPickUpOnly pickup in pickupScripts)
        {
            if (pickup == null) continue;

            if (pickup.deviceId == deviceId)
            {
                return pickup.IsHoldingPillow();
            }
        }

        return false;
    }

    private void RefreshHoldingCache()
    {
        PlayerPickUpOnly[] pickupScripts = FindObjectsOfType<PlayerPickUpOnly>(true);

        foreach (PlayerPickUpOnly pickup in pickupScripts)
        {
            if (pickup == null) continue;

            lastHoldingByDevice[pickup.deviceId] = pickup.IsHoldingPillow();
        }
    }

    private void ApplyMusicForScene(string sceneName)
    {
        AudioClip target;

        if (IsSceneInList(sceneName, finalResultMusicSceneNames))
        {
            target = finalResultMusic != null ? finalResultMusic : resultMusic;
        }
        else if (IsSceneInList(sceneName, resultMusicSceneNames))
        {
            target = resultMusic;
        }
        else
        {
            target = backgroundMusic;
        }

        PlayMusic(target);
    }

    private bool IsSceneInList(string sceneName, string[] sceneNames)
    {
        if (sceneNames == null) return false;

        foreach (string targetSceneName in sceneNames)
        {
            if (string.IsNullOrWhiteSpace(targetSceneName)) continue;

            if (sceneName == targetSceneName.Trim())
            {
                return true;
            }
        }

        return false;
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayButtonMove()
    {
        PlayOneShot(buttonMoveClip);
    }

    public void PlayButtonClick()
    {
        PlayOneShot(buttonClickClip);
    }

    public void PlayConfirmRole()
    {
        PlayOneShot(confirmRoleClip);
    }

    public void PlayPickupPillow()
    {
        PlayOneShot(pickupPillowClip);
    }

    public void PlayThrowPillow()
    {
        PlayRandomOneShot(throwPillowClips);
    }

    public void PlayMeleePillow()
    {
        if (meleePillowClip != null)
        {
            PlayOneShot(meleePillowClip);
        }
        else
        {
            PlayThrowPillow();
        }
    }

    public void PlaySprayMenu()
    {
        if (sprayMenuClip != null)
        {
            PlayOneShot(sprayMenuClip);
        }
        else
        {
            PlayButtonMove();
        }
    }

    public void PlaySpray()
    {
        PlayOneShot(sprayClip);
    }

    public void PlayHit()
    {
        PlayOneShot(hitClip);
    }

    public void PlayDeath()
    {
        PlayOneShot(deathClip);
    }

    public void PlayOneShot(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    private void PlayRandomOneShot(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;

        List<AudioClip> validClips = new List<AudioClip>();

        foreach (AudioClip clip in clips)
        {
            if (clip != null)
            {
                validClips.Add(clip);
            }
        }

        if (validClips.Count == 0) return;

        int index = Random.Range(0, validClips.Count);
        PlayOneShot(validClips[index]);
    }

    private void PreloadAssignedAudioClips()
    {
        PreloadAudioClip(backgroundMusic);
        PreloadAudioClip(resultMusic);
        PreloadAudioClip(finalResultMusic);

        PreloadAudioClip(buttonMoveClip);
        PreloadAudioClip(buttonClickClip);
        PreloadAudioClip(confirmRoleClip);

        PreloadAudioClip(pickupPillowClip);
        PreloadAudioClip(meleePillowClip);
        PreloadAudioClip(sprayMenuClip);
        PreloadAudioClip(sprayClip);
        PreloadAudioClip(hitClip);
        PreloadAudioClip(deathClip);

        if (throwPillowClips == null) return;

        foreach (AudioClip clip in throwPillowClips)
        {
            PreloadAudioClip(clip);
        }
    }

    private void PreloadAudioClip(AudioClip clip)
    {
        if (clip == null) return;

        if (clip.loadState == AudioDataLoadState.Unloaded)
        {
            clip.LoadAudioData();
        }
    }
}