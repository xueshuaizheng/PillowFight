// // using System;
// // using System.Collections;
// // using System.Collections.Generic;
// // using UnityEngine;

// // public class EventManager : MonoBehaviour
// // {
// //     public static EventManager instance;

// //     #region Events
// //     // 玩家移动 (旧版)
// //     public delegate void DPlayerMove(Vector2 dir, bool playerIdentity);
// //     public event DPlayerMove OnPlayerMove;

// //     // 玩家拾取枕头 (旧版)
// //     public delegate void DPlayerPickPillow();
// //     public event DPlayerPickPillow OnPlayerPickPillow;

// //     // ==================【统一设备ID版】==================
// //     // 玩家投掷枕头 (按手柄 Y 键)
// //     public delegate void DPlayerThrow(int deviceId);
// //     public event DPlayerThrow OnPlayerThrow;

// //     // 玩家近战击打 (按手柄 X 键)
// //     public delegate void DPlayerMelee(int deviceId);
// //     public event DPlayerMelee OnPlayerMelee;

// //     // 玩家瞄准
// //     public delegate void DPlayerTarget(Vector2 dir, int deviceId);
// //     public event DPlayerTarget OnPlayerTarget;

// //     // 带设备ID的移动广播
// //     public delegate void DPlayerMoveForPlayer(Vector2 dir, int deviceId);
// //     public event DPlayerMoveForPlayer OnPlayerMoveForPlayer;

// //     // 带设备ID的拾取广播 (按手柄 RT 键)
// //     public delegate void DPlayerPickForPlayer(int deviceId);
// //     public event DPlayerPickForPlayer OnPlayerPickForPlayer;

// //     // 加速与喷漆轮盘广播
// //     public delegate void DPlayerSprintForPlayer(bool isSprinting, int deviceId);
// //     public event DPlayerSprintForPlayer OnPlayerSprintForPlayer;

// //     public delegate void DPlayerSprayMenu(bool isOpen, int deviceId);
// //     public event DPlayerSprayMenu OnPlayerSprayMenu;
// //     #endregion

// //     private void Awake()
// //     {
// //         if (instance != this && instance != null)
// //         {
// //             Destroy(this.gameObject);
// //             return;
// //         }
// //         instance = this;
// //         DontDestroyOnLoad(this.gameObject);
// //     }

// //     #region 触发的方法
// //     public void TriggerOnPlayerMove(Vector2 dir, bool playerIdentity) => OnPlayerMove?.Invoke(dir, playerIdentity);
// //     public void TriggerOnPlayerPickPillow() => OnPlayerPickPillow?.Invoke();

// //     // 对齐新版核心调用方法
// //     public void TriggerOnPlayerThrow(int deviceId) => OnPlayerThrow?.Invoke(deviceId);
// //     public void TriggerOnPlayerMelee(int deviceId) => OnPlayerMelee?.Invoke(deviceId);
// //     public void TriggerOnPlayerTarget(Vector2 dir, int deviceId) => OnPlayerTarget?.Invoke(dir, deviceId);
// //     public void TriggerOnPlayerMoveForPlayer(Vector2 dir, int deviceId) => OnPlayerMoveForPlayer?.Invoke(dir, deviceId);
// //     public void TriggerOnPlayerPickForPlayer(int deviceId) => OnPlayerPickForPlayer?.Invoke(deviceId);
// //     public void TriggerOnPlayerSprintForPlayer(bool isSprinting, int deviceId) => OnPlayerSprintForPlayer?.Invoke(isSprinting, deviceId);
// //     public void TriggerOnPlayerSprayMenu(bool isOpen, int deviceId) => OnPlayerSprayMenu?.Invoke(isOpen, deviceId);
// //     #endregion
// // }
// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class EventManager : MonoBehaviour
// {
//     public static EventManager instance;

//     #region Events
//     public delegate void DPlayerMove(Vector2 dir, bool playerIdentity);
//     public event DPlayerMove OnPlayerMove;

//     public delegate void DPlayerPickPillow();
//     public event DPlayerPickPillow OnPlayerPickPillow;

//     public delegate void DPlayerThrow(int deviceId);
//     public event DPlayerThrow OnPlayerThrow;

//     public delegate void DPlayerMelee(int deviceId);
//     public event DPlayerMelee OnPlayerMelee;

//     public delegate void DPlayerTarget(Vector2 dir, int deviceId);
//     public event DPlayerTarget OnPlayerTarget;

//     public delegate void DPlayerMoveForPlayer(Vector2 dir, int deviceId);
//     public event DPlayerMoveForPlayer OnPlayerMoveForPlayer;

//     public delegate void DPlayerPickForPlayer(int deviceId);
//     public event DPlayerPickForPlayer OnPlayerPickForPlayer;

//     public delegate void DPlayerSprintForPlayer(bool isSprinting, int deviceId);
//     public event DPlayerSprintForPlayer OnPlayerSprintForPlayer;

//     public delegate void DPlayerSprayMenu(bool isOpen, int deviceId);
//     public event DPlayerSprayMenu OnPlayerSprayMenu;

//     // 新增：玩家主动显示瞄准预测线
//     public event Action<int> OnPlayerAimHint;
//     #endregion

//     private void Awake()
//     {
//         if (instance != this && instance != null)
//         {
//             Destroy(this.gameObject);
//             return;
//         }

//         instance = this;
//         DontDestroyOnLoad(this.gameObject);
//     }

//     #region 触发的方法
//     public void TriggerOnPlayerMove(Vector2 dir, bool playerIdentity) => OnPlayerMove?.Invoke(dir, playerIdentity);
//     public void TriggerOnPlayerPickPillow() => OnPlayerPickPillow?.Invoke();

//     public void TriggerOnPlayerThrow(int deviceId) => OnPlayerThrow?.Invoke(deviceId);
//     public void TriggerOnPlayerMelee(int deviceId) => OnPlayerMelee?.Invoke(deviceId);
//     public void TriggerOnPlayerTarget(Vector2 dir, int deviceId) => OnPlayerTarget?.Invoke(dir, deviceId);
//     public void TriggerOnPlayerMoveForPlayer(Vector2 dir, int deviceId) => OnPlayerMoveForPlayer?.Invoke(dir, deviceId);
//     public void TriggerOnPlayerPickForPlayer(int deviceId) => OnPlayerPickForPlayer?.Invoke(deviceId);
//     public void TriggerOnPlayerSprintForPlayer(bool isSprinting, int deviceId) => OnPlayerSprintForPlayer?.Invoke(isSprinting, deviceId);
//     public void TriggerOnPlayerSprayMenu(bool isOpen, int deviceId) => OnPlayerSprayMenu?.Invoke(isOpen, deviceId);

//     public void TriggerOnPlayerAimHint(int deviceId)
//     {
//         OnPlayerAimHint?.Invoke(deviceId);
//     }

//     public void CallPlayerAimHint(int deviceId)
//     {
//         TriggerOnPlayerAimHint(deviceId);
//     }
//     #endregion
// }

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager instance;

    #region Events
    public delegate void DPlayerMove(Vector2 dir, bool playerIdentity);
    public event DPlayerMove OnPlayerMove;

    public delegate void DPlayerPickPillow();
    public event DPlayerPickPillow OnPlayerPickPillow;

    public delegate void DPlayerThrow(int deviceId);
    public event DPlayerThrow OnPlayerThrow;

    public delegate void DPlayerMelee(int deviceId);
    public event DPlayerMelee OnPlayerMelee;

    public delegate void DPlayerTarget(Vector2 dir, int deviceId);
    public event DPlayerTarget OnPlayerTarget;

    public delegate void DPlayerMoveForPlayer(Vector2 dir, int deviceId);
    public event DPlayerMoveForPlayer OnPlayerMoveForPlayer;

    public delegate void DPlayerPickForPlayer(int deviceId);
    public event DPlayerPickForPlayer OnPlayerPickForPlayer;

    public delegate void DPlayerSprintForPlayer(bool isSprinting, int deviceId);
    public event DPlayerSprintForPlayer OnPlayerSprintForPlayer;

    public delegate void DPlayerSprayMenu(bool isOpen, int deviceId);
    public event DPlayerSprayMenu OnPlayerSprayMenu;

    // 新增：玩家主动显示瞄准预测线，例如 LB 键
    public event Action<int> OnPlayerAimHint;
    #endregion

    private void Awake()
    {
        if (instance != this && instance != null)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    #region 触发的方法
    public void TriggerOnPlayerMove(Vector2 dir, bool playerIdentity) => OnPlayerMove?.Invoke(dir, playerIdentity);
    public void TriggerOnPlayerPickPillow() => OnPlayerPickPillow?.Invoke();

    public void TriggerOnPlayerThrow(int deviceId) => OnPlayerThrow?.Invoke(deviceId);
    public void TriggerOnPlayerMelee(int deviceId) => OnPlayerMelee?.Invoke(deviceId);
    public void TriggerOnPlayerTarget(Vector2 dir, int deviceId) => OnPlayerTarget?.Invoke(dir, deviceId);
    public void TriggerOnPlayerMoveForPlayer(Vector2 dir, int deviceId) => OnPlayerMoveForPlayer?.Invoke(dir, deviceId);
    public void TriggerOnPlayerPickForPlayer(int deviceId) => OnPlayerPickForPlayer?.Invoke(deviceId);
    public void TriggerOnPlayerSprintForPlayer(bool isSprinting, int deviceId) => OnPlayerSprintForPlayer?.Invoke(isSprinting, deviceId);
    public void TriggerOnPlayerSprayMenu(bool isOpen, int deviceId) => OnPlayerSprayMenu?.Invoke(isOpen, deviceId);

    public void TriggerOnPlayerAimHint(int deviceId)
    {
        OnPlayerAimHint?.Invoke(deviceId);
    }

    // 兼容你之前版本里的名字
    public void CallPlayerAimHint(int deviceId)
    {
        TriggerOnPlayerAimHint(deviceId);
    }
    #endregion
}
