//using System;
//using UnityEngine;

//public class PlayerMove : MonoBehaviour
//{
//    [SerializeField] private Rigidbody playerRb;
//    [SerializeField] private float gravitySpeed = 5f;
//    [SerializeField] private float moveSpeed = 10f;
//    [SerializeField] private float runSpeed = 15f;

//    [Header("负重设置")]
//    [SerializeField]
//    [Tooltip("拿着枕头时的速度倍率")]
//    private float carrySpeedMultiplier = 0.6f;

//    [Header("急停/刹车设置")]
//    [SerializeField] private float brakeDuration = 0.4f;

//    [SerializeField] private float turnSpeed = 720f;
//    [SerializeField] private Transform facingRoot;

//    // === 【新增接口】：供喷漆脚本告知当前是否正在选喷漆 ===
//    public bool IsSelectingSpray { get; set; } = false;

//    // 向外暴露只读的 inputDir，方便喷漆轮盘读取摇杆象限
//    public Vector2 InputDir => inputDir;
//    public Transform FacingRoot => facingRoot;

//    private Vector2 inputDir;
//    private Vector3 initialMoveForward;
//    private Vector3 initialMoveRight;
//    private float _baseWalkSpeed;

//    private PlayerPickUpOnly _pickUpScript;

//    public bool IsBraking { get; private set; }
//    public bool IsRunning { get; private set; }

//    private float _brakeTimer;
//    private Vector3 _brakeDirection;
//    private bool _wasRunningLastFrame;
//    private bool _isSprintKeyPressed;

//    [Header("设备绑定")]
//    public int deviceId = -1;

//    public float MoveSpeed
//    {
//        get => moveSpeed;
//        set => moveSpeed = value;
//    }

//    public bool IsMoving => inputDir.sqrMagnitude > 0.01f;

//    private void Awake()
//    {
//        _baseWalkSpeed = moveSpeed;
//        _pickUpScript = GetComponentInChildren<PlayerPickUpOnly>();
//        CacheMoveAxes();
//        CacheFacingRoot();
//    }

//    public void SetDeviceId(int id)
//    {
//        deviceId = id;
//        PlayerPickUpOnly pickUp = GetComponentInChildren<PlayerPickUpOnly>();
//        if (pickUp != null) pickUp.deviceId = id;
//        ArcAimThrow throwScript = GetComponentInChildren<ArcAimThrow>();
//        if (throwScript != null) throwScript.deviceId = id;
//        PlayerHealth health = GetComponentInChildren<PlayerHealth>();
//        if (health != null) health.deviceId = id;
//    }

//    private void OnEnable()
//    {
//        if (EventManager.instance != null)
//        {
//            EventManager.instance.OnPlayerMoveForPlayer += PlayerMoveControlForPlayer;
//            EventManager.instance.OnPlayerSprintForPlayer += PlayerSprintControlForPlayer;
//        }
//    }

//    private void OnDisable()
//    {
//        if (EventManager.instance != null)
//        {
//            EventManager.instance.OnPlayerMoveForPlayer -= PlayerMoveControlForPlayer;
//            EventManager.instance.OnPlayerSprintForPlayer -= PlayerSprintControlForPlayer;
//        }
//    }

//    void Update()
//    {
//        if (moveSpeed <= 0.01f)
//        {
//            IsBraking = false;
//            IsRunning = false;
//            _wasRunningLastFrame = false;
//            return;
//        }

//        // ==================【核心修改：选喷漆时锁死移动物理】==================
//        if (IsSelectingSpray)
//        {
//            IsRunning = false;
//            _wasRunningLastFrame = false;
//            IsBraking = false;
//            // 仅仅应用重力，不计算任何摇杆带来的位移
//            transform.position += CalculateGravityMove();
//            return;
//        }
//        // ======================================================================

//        bool isCarryingPillow = _pickUpScript != null && _pickUpScript.IsHoldingPillow();
//        float currentMultiplier = isCarryingPillow ? carrySpeedMultiplier : 1f;

//        float currentWalkSpeed = _baseWalkSpeed * currentMultiplier;
//        float currentRunSpeed = runSpeed * currentMultiplier;

//        if (IsBraking)
//        {
//            _brakeTimer -= Time.deltaTime;
//            if (_brakeTimer <= 0)
//            {
//                IsBraking = false;
//            }
//            else
//            {
//                float progress = _brakeTimer / brakeDuration;
//                float slideSpeed = Mathf.Lerp(0f, currentRunSpeed, progress);
//                Vector3 slideMove = _brakeDirection * slideSpeed * Time.deltaTime;
//                transform.position += slideMove + CalculateGravityMove();
//                IsRunning = false;
//                return;
//            }
//        }

//        bool wantsToRunThisFrame = IsMoving && _isSprintKeyPressed;

//        if (_wasRunningLastFrame && !wantsToRunThisFrame)
//        {
//            IsBraking = true;
//            _brakeTimer = brakeDuration;
//            _brakeDirection = facingRoot != null ? facingRoot.forward : transform.forward;
//            _brakeDirection.y = 0;
//            _brakeDirection.Normalize();
//            IsRunning = false;
//            _wasRunningLastFrame = false;
//            return;
//        }

//        IsRunning = wantsToRunThisFrame;

//        if (IsMoving)
//        {
//            moveSpeed = IsRunning ? currentRunSpeed : currentWalkSpeed;
//        }
//        else
//        {
//            moveSpeed = currentWalkSpeed;
//        }

//        Vector3 totalMove = CalculatePlayerMove() + CalculateGravityMove();
//        TurnToMoveDirection();
//        transform.position += totalMove;

//        _wasRunningLastFrame = IsRunning;
//    }

//    void PlayerMoveControlForPlayer(Vector2 dir, int broadcastId)
//    {
//        if (broadcastId != deviceId) return;
//        inputDir = dir;
//    }

//    void PlayerSprintControlForPlayer(bool isSprinting, int broadcastId)
//    {
//        if (broadcastId != deviceId) return;
//        _isSprintKeyPressed = isSprinting;
//    }

//    Vector3 CalculatePlayerMove()
//    {
//        return GetMoveDirection() * Time.deltaTime * moveSpeed;
//    }

//    Vector3 CalculateGravityMove()
//    {
//        return initialMoveRight * gravitySpeed * Time.deltaTime;
//    }

//    private Vector3 GetMoveDirection()
//    {
//        Vector2 clampedInput = Vector2.ClampMagnitude(inputDir, 1f);
//        Vector3 moveDir = initialMoveRight * clampedInput.x + initialMoveForward * clampedInput.y;
//        moveDir.y = 0f;
//        return moveDir.sqrMagnitude > 0.01f ? moveDir.normalized : Vector3.zero;
//    }

//    private void TurnToMoveDirection()
//    {
//        if (facingRoot == null || inputDir.sqrMagnitude <= 0.01f) return;

//        Vector3 facingDir = GetMoveDirection();
//        if (facingDir.sqrMagnitude <= 0.01f) return;

//        Quaternion targetRotation = Quaternion.LookRotation(facingDir.normalized, Vector3.up);
//        if (turnSpeed <= 0f)
//        {
//            facingRoot.rotation = targetRotation;
//            return;
//        }

//        facingRoot.rotation = Quaternion.RotateTowards(
//            facingRoot.rotation,
//            targetRotation,
//            turnSpeed * Time.deltaTime);
//    }

//    private void CacheMoveAxes()
//    {
//        initialMoveForward = FlattenDirection(transform.forward, Vector3.forward);
//        initialMoveRight = FlattenDirection(transform.right, Vector3.right);
//    }

//    private void CacheFacingRoot()
//    {
//        if (facingRoot == null)
//        {
//            ArcAimThrow throwControl = GetComponentInChildren<ArcAimThrow>();
//            facingRoot = throwControl != null ? throwControl.transform : transform;
//        }
//    }

//    private static Vector3 FlattenDirection(Vector3 direction, Vector3 fallback)
//    {
//        direction.y = 0f;
//        if (direction.sqrMagnitude <= 0.0001f) return fallback;
//        return direction.normalized;
//    }
//}
using System;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private float gravitySpeed = 5f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float runSpeed = 15f;

    [Header("负重设置")]
    [SerializeField] private float carrySpeedMultiplier = 0.6f;

    [Header("急停/刹车设置")]
    [SerializeField] private float brakeDuration = 0.4f;

    [SerializeField] private float turnSpeed = 720f;
    [SerializeField] private Transform facingRoot;

    // === 【新增接口】：供喷漆脚本告知当前是否正在选喷漆 ===
    public bool IsSelectingSpray { get; set; } = false;
    public Vector2 InputDir => inputDir; // 供轮盘读取摇杆数据
    public Transform FacingRoot => facingRoot;

    private Vector2 inputDir;
    private Vector3 initialMoveForward;
    private Vector3 initialMoveRight;
    private float _baseWalkSpeed;

    private PlayerPickUpOnly _pickUpScript;

    public bool IsBraking { get; private set; }
    public bool IsRunning { get; private set; }

    private float _brakeTimer;
    private Vector3 _brakeDirection;
    private bool _wasRunningLastFrame;
    private bool _isSprintKeyPressed;

    [Header("设备绑定")]
    public int deviceId = -1;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    public bool IsMoving => inputDir.sqrMagnitude > 0.01f;

    private void Awake()
    {
        _baseWalkSpeed = moveSpeed;
        _pickUpScript = GetComponentInChildren<PlayerPickUpOnly>();
        CacheMoveAxes();
        CacheFacingRoot();
    }

    public void SetDeviceId(int id)
    {
        deviceId = id;
        PlayerPickUpOnly pickUp = GetComponentInChildren<PlayerPickUpOnly>();
        if (pickUp != null) pickUp.deviceId = id;
        ArcAimThrow throwScript = GetComponentInChildren<ArcAimThrow>();
        if (throwScript != null) throwScript.deviceId = id;
        PlayerHealth health = GetComponentInChildren<PlayerHealth>();
        if (health != null) health.deviceId = id;
    }

    private void OnEnable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerMoveForPlayer += PlayerMoveControlForPlayer;
            EventManager.instance.OnPlayerSprintForPlayer += PlayerSprintControlForPlayer;
        }
    }

    private void OnDisable()
    {
        if (EventManager.instance != null)
        {
            EventManager.instance.OnPlayerMoveForPlayer -= PlayerMoveControlForPlayer;
            EventManager.instance.OnPlayerSprintForPlayer -= PlayerSprintControlForPlayer;
        }
    }

    void Update()
    {
        if (moveSpeed <= 0.01f)
        {
            IsBraking = false; IsRunning = false; _wasRunningLastFrame = false;
            return;
        }

        // ==================【选喷漆时锁死移动物理】==================
        if (IsSelectingSpray)
        {
            IsRunning = false; _wasRunningLastFrame = false; IsBraking = false;
            transform.position += CalculateGravityMove(); // 仅保留重力
            return;
        }

        bool isCarryingPillow = _pickUpScript != null && _pickUpScript.IsHoldingPillow();
        float currentMultiplier = isCarryingPillow ? carrySpeedMultiplier : 1f;
        float currentWalkSpeed = _baseWalkSpeed * currentMultiplier;
        float currentRunSpeed = runSpeed * currentMultiplier;

        if (IsBraking)
        {
            _brakeTimer -= Time.deltaTime;
            if (_brakeTimer <= 0) IsBraking = false;
            else
            {
                float progress = _brakeTimer / brakeDuration;
                float slideSpeed = Mathf.Lerp(0f, currentRunSpeed, progress);
                transform.position += _brakeDirection * slideSpeed * Time.deltaTime + CalculateGravityMove();
                IsRunning = false; return;
            }
        }

        bool wantsToRunThisFrame = IsMoving && _isSprintKeyPressed;
        if (_wasRunningLastFrame && !wantsToRunThisFrame)
        {
            IsBraking = true; _brakeTimer = brakeDuration;
            _brakeDirection = facingRoot != null ? facingRoot.forward : transform.forward;
            _brakeDirection.y = 0; _brakeDirection.Normalize();
            IsRunning = false; _wasRunningLastFrame = false; return;
        }

        IsRunning = wantsToRunThisFrame;
        moveSpeed = IsMoving ? (IsRunning ? currentRunSpeed : currentWalkSpeed) : currentWalkSpeed;

        transform.position += CalculatePlayerMove() + CalculateGravityMove();
        TurnToMoveDirection();
        _wasRunningLastFrame = IsRunning;
    }

    void PlayerMoveControlForPlayer(Vector2 dir, int broadcastId) { if (broadcastId == deviceId) inputDir = dir; }
    void PlayerSprintControlForPlayer(bool isSprinting, int broadcastId) { if (broadcastId == deviceId) _isSprintKeyPressed = isSprinting; }
    Vector3 CalculatePlayerMove() => GetMoveDirection() * Time.deltaTime * moveSpeed;
    Vector3 CalculateGravityMove() => initialMoveRight * gravitySpeed * Time.deltaTime;

    private Vector3 GetMoveDirection()
    {
        Vector2 clampedInput = Vector2.ClampMagnitude(inputDir, 1f);
        Vector3 moveDir = initialMoveRight * clampedInput.x + initialMoveForward * clampedInput.y;
        moveDir.y = 0f;
        return moveDir.sqrMagnitude > 0.01f ? moveDir.normalized : Vector3.zero;
    }

    private void TurnToMoveDirection()
    {
        if (facingRoot == null || inputDir.sqrMagnitude <= 0.01f) return;
        Vector3 facingDir = GetMoveDirection();
        if (facingDir.sqrMagnitude <= 0.01f) return;
        facingRoot.rotation = Quaternion.RotateTowards(facingRoot.rotation, Quaternion.LookRotation(facingDir.normalized, Vector3.up), turnSpeed * Time.deltaTime);
    }

    private void CacheMoveAxes()
    {
        initialMoveForward = FlattenDirection(transform.forward, Vector3.forward);
        initialMoveRight = FlattenDirection(transform.right, Vector3.right);
    }

    private void CacheFacingRoot()
    {
        if (facingRoot == null)
        {
            ArcAimThrow throwControl = GetComponentInChildren<ArcAimThrow>();
            facingRoot = throwControl != null ? throwControl.transform : transform;
        }
    }

    private static Vector3 FlattenDirection(Vector3 direction, Vector3 fallback)
    {
        direction.y = 0f;
        return direction.sqrMagnitude <= 0.0001f ? fallback : direction.normalized;
    }
}