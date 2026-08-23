using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    private PlayerInput _playerInput;
    private int _boundDeviceId;
    private bool _isKeyboardProfile;

    private InputAction _moveAction;
    private InputAction _targetAction;
    private InputAction _shootAction;     // 映射为：投掷枕头 (手柄 Y 键)
    private InputAction _pickAction;      // 映射为：捡起枕头 (手柄 RT 键)
    private InputAction _sprintAction;    // 映射为：加速冲刺 (手柄 B 键)
    private InputAction _meleeAction;     // 映射为：近战拍打 (手柄 X 键)
    private InputAction _sprayMenuAction; // 映射为：喷漆轮盘 (手柄 RB 键)

    [Header("Freeze State")]
    public bool isFrozen = false;
    public GameObject freezeVFX;

    private float _originalMoveSpeed;
    private Coroutine _freezeCoroutine;

    public void BindFromLobbyData(int playerSlotId, int boundDeviceId, bool isKeyboardProfile)
    {
        _boundDeviceId = boundDeviceId;
        _isKeyboardProfile = isKeyboardProfile;
    }

    public void InitializeInputBindings()
    {
        _playerInput = GetComponent<PlayerInput>();
        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogError($"[PlayerController] Device {_boundDeviceId} has no PlayerInput actions.");
            return;
        }

        InputActionAsset actions = _playerInput.actions;

        _moveAction = actions.FindAction("Move", throwIfNotFound: false);
        _targetAction = actions.FindAction("Target", throwIfNotFound: false);
        _shootAction = actions.FindAction("Shoot", throwIfNotFound: false); // 投掷
        _pickAction = actions.FindAction("Pick", throwIfNotFound: false);   // 拾取
        _sprintAction = actions.FindAction("Sprint", throwIfNotFound: false);
        _meleeAction = actions.FindAction("Melee", throwIfNotFound: false) ?? actions.FindAction("Attack", throwIfNotFound: false);
        _sprayMenuAction = actions.FindAction("SprayMenu", throwIfNotFound: false);

        // ==================【核心修复：独立按键事件流绑定】==================

        // 1. 投掷动作 (手柄 Y 键)：按下瞬间立刻通知动画机，拒绝等待松开信号
        if (_shootAction != null)
        {
            _shootAction.started += OnShootStarted;
        }

        // 2. 拾取动作 (手柄 RT 键)：按下瞬间触发范围索敌拾取
        if (_pickAction != null)
        {
            _pickAction.started += OnPickStarted;
        }

        // 3. 近战动作 (手柄 X 键)：按下瞬间触发近战扇形判定
        if (_meleeAction != null)
        {
            _meleeAction.started += OnMeleeStarted;
        }

        // 4. 移动、瞄准、加速、喷漆维持原样
        if (_moveAction != null) { _moveAction.performed += OnMove; _moveAction.canceled += OnMove; }
        if (_targetAction != null) { _targetAction.performed += OnTarget; _targetAction.canceled += OnTarget; }
        if (_sprintAction != null) { _sprintAction.started += OnSprint; _sprintAction.canceled += OnSprint; }
        if (_sprayMenuAction != null)
        {
            _sprayMenuAction.started += ctx => EventManager.instance?.TriggerOnPlayerSprayMenu(true, _boundDeviceId);
            _sprayMenuAction.canceled += ctx => EventManager.instance?.TriggerOnPlayerSprayMenu(false, _boundDeviceId);
        }
    }

    private void OnDestroy()
    {
        if (_shootAction != null) _shootAction.started -= OnShootStarted;
        if (_pickAction != null) _pickAction.started -= OnPickStarted;
        if (_meleeAction != null) _meleeAction.started -= OnMeleeStarted;

        if (_moveAction != null) { _moveAction.performed -= OnMove; _moveAction.canceled -= OnMove; }
        if (_targetAction != null) { _targetAction.performed -= OnTarget; _targetAction.canceled -= OnTarget; }
        if (_sprintAction != null) { _sprintAction.started -= OnSprint; _sprintAction.canceled -= OnSprint; }
    }

    private bool IsInputAllowedForThisPlayer(InputAction.CallbackContext context)
    {
        InputDevice device = context.control.device;
        if (!device.added) return false;
        if (device.deviceId == _boundDeviceId) return true;
        if (_isKeyboardProfile && (device is Mouse || device is Keyboard)) return true;
        return false;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;
        Vector2 dir = context.ReadValue<Vector2>();
        EventManager.instance?.TriggerOnPlayerMoveForPlayer(dir, _boundDeviceId);
    }

    private void OnTarget(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;
        Vector2 raw = context.ReadValue<Vector2>();
        // The gameplay world axes face opposite to screen-space mouse axes.
        // Reverse both components so the character faces and throws toward
        // the cursor instead of 180 degrees away from it.
        Vector2 aim = (_isKeyboardProfile && context.control.device is Mouse)
            ? ConvertMousePositionToAim(raw, new Vector2(Screen.width, Screen.height))
            : raw;
        EventManager.instance?.TriggerOnPlayerTarget(aim, _boundDeviceId);
    }

    public static Vector2 ConvertMousePositionToAim(Vector2 mousePosition, Vector2 screenSize)
    {
        return (screenSize * 0.5f - mousePosition).normalized;
    }

    // 【修改点】：按下投掷键(Y)时直接触发 OnPlayerThrow 广播
    private void OnShootStarted(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;

        Debug.Log($"[输入控制] 玩家 {_boundDeviceId} 按下 Y 键，申请投掷枕头。");
        EventManager.instance?.TriggerOnPlayerThrow(_boundDeviceId);
    }

    // 【修改点】：按下拾取键(RT)时触发 OnPlayerPickForPlayer 广播
    private void OnPickStarted(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;

        Debug.Log($"[输入控制] 玩家 {_boundDeviceId} 按下 RT 键，申请拾取枕头。");
        EventManager.instance?.TriggerOnPlayerPickForPlayer(_boundDeviceId);
    }

    private void OnSprint(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;
        EventManager.instance?.TriggerOnPlayerSprintForPlayer(context.ReadValueAsButton(), _boundDeviceId);
    }

    private void OnMeleeStarted(InputAction.CallbackContext context)
    {
        if (isFrozen) return;
        if (!IsInputAllowedForThisPlayer(context)) return;

        Debug.Log($"[输入控制] 玩家 {_boundDeviceId} 按下 X 键，触发近战拍击。");
        EventManager.instance?.TriggerOnPlayerMelee(_boundDeviceId);
    }

    public void Freeze(float duration)
    {
        if (isFrozen) return;
        isFrozen = true;
        PlayerMove playerMove = GetComponent<PlayerMove>();
        if (playerMove != null) { _originalMoveSpeed = playerMove.MoveSpeed; playerMove.MoveSpeed = 0f; }
        if (_freezeCoroutine != null) StopCoroutine(_freezeCoroutine);
        _freezeCoroutine = StartCoroutine(UnfreezeAfter(duration));
    }

    private IEnumerator UnfreezeAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        Unfreeze();
    }

    public void Unfreeze()
    {
        if (!isFrozen) return;
        isFrozen = false;
        PlayerMove playerMove = GetComponent<PlayerMove>();
        if (playerMove != null) playerMove.MoveSpeed = _originalMoveSpeed;
        if (freezeVFX != null) { Destroy(freezeVFX); freezeVFX = null; }
        if (_freezeCoroutine != null) { StopCoroutine(_freezeCoroutine); _freezeCoroutine = null; }
    }
}
