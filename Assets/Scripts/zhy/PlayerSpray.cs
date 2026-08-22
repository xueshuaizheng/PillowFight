using UnityEngine;
using UnityEngine.UI;

public class PlayerSpray : MonoBehaviour
{
    [Header("=== 6槽喷漆配置 ===")]
    [Tooltip("6个喷漆的材质贴图 (按顺时针依次对应 0 到 5)")]
    public Sprite[] spraySprites = new Sprite[6];

    [Tooltip("用来展示喷漆痕迹的平面预制体(自带SpriteRenderer)")]
    public GameObject sprayDecalPrefab;

    [Tooltip("喷漆的缩放大小 (默认调大到 5.0f，可在 Inspector 面板随时微调)")]
    public float sprayScale = 5.0f;

    [Tooltip("喷漆出现在角色朝向前方多远的距离")]
    public float sprayDistance = 2.5f;

    [Tooltip("喷漆在地面上留存的秒数 (2秒后自动消失)")]
    public float sprayDuration = 2.0f; // 【核心新增】：控制喷漆消失时间的参数

    public LayerMask groundLayer;

    [Header("=== UI圆盘绑定 ===")]
    [Tooltip("角色头顶的轮盘Canvas物体的引用")]
    public GameObject sprayMenuCanvas;

    [Tooltip("6个高亮选中扇形UI提示 (顺时针 0 ~ 5)")]
    public GameObject[] highlightSectors = new GameObject[6];

    private PlayerMove _playerMove;
    private bool _isMenuOpen = false;
    private int _currentSelectedIndex = 0;

    private Vector2 _pureStickInput = Vector2.zero;

    private void Awake()
    {
        _playerMove = GetComponent<PlayerMove>() ?? GetComponentInParent<PlayerMove>() ?? GetComponentInChildren<PlayerMove>();

        if (_playerMove == null)
        {
            Debug.LogError("[喷漆系统] 找不到 PlayerMove 核心组件！");
        }

        if (sprayMenuCanvas != null)
            sprayMenuCanvas.SetActive(false);

        HideAllHighlights();
    }

    private void OnEnable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerSprayMenu += HandleSprayMenuToggle;
            EventManager.instance.OnPlayerMoveForPlayer += UpdateLocalStickInput;
        }
    }

    private void OnDisable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerSprayMenu -= HandleSprayMenuToggle;
            EventManager.instance.OnPlayerMoveForPlayer -= UpdateLocalStickInput;
        }
    }

    private void UpdateLocalStickInput(Vector2 dir, int incomingDeviceId)
    {
        if (_playerMove == null || incomingDeviceId != _playerMove.deviceId) return;
        _pureStickInput = dir;
    }

    private void Update()
    {
        if (!_isMenuOpen || _playerMove == null) return;

        if (_pureStickInput.magnitude > 0.2f)
        {
            float angle = Mathf.Atan2(_pureStickInput.y, _pureStickInput.x) * Mathf.Rad2Deg;
            if (angle < 0) angle += 360f;

            if (angle >= 60f && angle < 120f) _currentSelectedIndex = 0;
            else if (angle >= 0f && angle < 60f) _currentSelectedIndex = 1;
            else if (angle >= 300f && angle <= 360f) _currentSelectedIndex = 2;
            else if (angle >= 240f && angle < 300f) _currentSelectedIndex = 3;
            else if (angle >= 180f && angle < 240f) _currentSelectedIndex = 4;
            else if (angle >= 120f && angle < 180f) _currentSelectedIndex = 5;

            UpdateUIHighlights();
        }
    }

    private void HandleSprayMenuToggle(bool isOpen, int incomingDeviceId)
    {
        if (_playerMove == null || incomingDeviceId != _playerMove.deviceId) return;

        _isMenuOpen = isOpen;
        _playerMove.IsSelectingSpray = isOpen;

        if (isOpen)
        {
            if (sprayMenuCanvas != null) sprayMenuCanvas.SetActive(true);
            _currentSelectedIndex = 0;
            UpdateUIHighlights();
        }
        else
        {
            if (sprayMenuCanvas != null) sprayMenuCanvas.SetActive(false);
            ExecuteSpray();
            _pureStickInput = Vector2.zero;
        }
    }

    private void UpdateUIHighlights()
    {
        HideAllHighlights();
        if (highlightSectors == null || highlightSectors.Length == 0) return;

        if (_currentSelectedIndex >= 0 && _currentSelectedIndex < highlightSectors.Length)
        {
            if (highlightSectors[_currentSelectedIndex] != null)
            {
                highlightSectors[_currentSelectedIndex].SetActive(true);
            }
        }
    }

    private void HideAllHighlights()
    {
        if (highlightSectors == null) return;
        foreach (var sector in highlightSectors)
        {
            if (sector != null) sector.SetActive(false);
        }
    }

    private void ExecuteSpray()
    {
        if (sprayDecalPrefab == null) return;

        Sprite finalActiveSprite = null;
        if (_currentSelectedIndex < spraySprites.Length && spraySprites[_currentSelectedIndex] != null)
        {
            finalActiveSprite = spraySprites[_currentSelectedIndex];
        }
        else
        {
            foreach (var s in spraySprites)
            {
                if (s != null) { finalActiveSprite = s; break; }
            }
        }

        if (finalActiveSprite == null) return;

        Transform facing = _playerMove.FacingRoot != null ? _playerMove.FacingRoot : transform;

        Vector3 horizontalForward = facing.forward;
        horizontalForward.y = 0f;
        if (horizontalForward.sqrMagnitude < 0.01f) horizontalForward = _playerMove.transform.forward;
        horizontalForward.Normalize();

        Vector3 spawnTargetPos = _playerMove.transform.position + horizontalForward * sprayDistance;

        LayerMask maskToUse = groundLayer.value == 0 ? ~0 : groundLayer;

        if (Physics.Raycast(spawnTargetPos + Vector3.up * 4f, Vector3.down, out RaycastHit hit, 12f, maskToUse))
        {
            Vector3 finalSpawnPos = hit.point + Vector3.up * 0.02f;
            GameObject decalInstance = Instantiate(sprayDecalPrefab, finalSpawnPos, Quaternion.LookRotation(hit.normal, horizontalForward));

            decalInstance.transform.localScale = Vector3.one * sprayScale;

            SpriteRenderer sr = decalInstance.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.sprite = finalActiveSprite;

            // 【核心修改点】：在正常落地生成时，命令 Unity 在指定时间后自动销毁这个实例
            Destroy(decalInstance, sprayDuration);
        }
        else
        {
            Vector3 fallbackPos = spawnTargetPos;
            fallbackPos.y = _playerMove.transform.position.y + 0.02f;

            GameObject decalInstance = Instantiate(sprayDecalPrefab, fallbackPos, Quaternion.LookRotation(Vector3.up, horizontalForward));

            decalInstance.transform.localScale = Vector3.one * sprayScale;

            SpriteRenderer sr = decalInstance.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.sprite = finalActiveSprite;

            // 【核心修改点】：在悬空保底生成时，同样执行自动销毁
            Destroy(decalInstance, sprayDuration);
        }
    }
}