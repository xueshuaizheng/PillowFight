// // // using UnityEngine;

// // // [RequireComponent(typeof(LineRenderer))] // 自动添加用来画箭头的组件
// // // public class StraightAimThrowTest : MonoBehaviour
// // // {
// // //     [Header("引用配置")]
// // //     [Tooltip("拖入你的‘直线枕头’预制体")]
// // //     public GameObject pillowPrefab; 
// // //     [Tooltip("枕头生成的位置（如右手）")]
// // //     public Transform holdPoint;     

// // //     [Header("发射配置 (核心手感点)")]
// // //     [Tooltip("直线飞出的强力速度 (越大越直)")]
// // //     public float throwSpeed = 40f; 

// // //     [Header("方向指示箭头")]
// // //     [Tooltip("指示箭头的长度")]
// // //     public float arrowLength = 2f;

// // //     private LineRenderer aimArrow;

// // //     void Start()
// // //     {
// // //         aimArrow = GetComponent<LineRenderer>();
// // //         // 初始化箭头样式：前粗后细，或者统一细线，看你喜欢
// // //         aimArrow.positionCount = 2;
// // //         aimArrow.startWidth = 0.05f;
// // //         aimArrow.endWidth = 0.05f; 
// // //         aimArrow.useWorldSpace = true; // 保持全局空间，跟随角色转动
// // //     }

// // //     void Update()
// // //     {
// // //         // 1. 瞄准逻辑（实时调整朝向和箭头）
// // //         AimWithMouse();

// // //         // 2. 按下空格键发射
// // //         if (Input.GetKeyDown(KeyCode.Space))
// // //         {
// // //             ThrowPillowStraight();
// // //         }
// // //     }

// // //     /// <summary>
// // //     /// 核心逻辑：鼠标相对于角色的方向控制角色朝向
// // //     /// </summary>
// // //     void AimWithMouse()
// // //     {
// // //         // 创建一个完全水平的虚拟地平面，高度和玩家一样
// // //         Plane groundPlane = new Plane(Vector3.up, transform.position);
// // //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

// // //         // 如果射线打到了虚拟地平面
// // //         if (groundPlane.Raycast(ray, out float distance))
// // //         {
// // //             // 获取鼠标在 3D 平面的坐标
// // //             Vector3 targetPoint = ray.GetPoint(distance);
            
// // //             // 计算【鼠标相对于角色】的方向
// // //             Vector3 direction = targetPoint - transform.position;
// // //             direction.y = 0; // 抹平Y轴差，保持角色绝对水平旋转

// // //             // 让角色（发射器）始终面向这个方向
// // //             if (direction.magnitude > 0.1f) // 防止鼠标太近时的抖动
// // //             {
// // //                 transform.forward = direction.normalized;
// // //             }

// // //             // 更新方向指示箭头（让它出现在脚下或发射点前面）
// // //             aimArrow.SetPosition(0, holdPoint.position);
// // //             aimArrow.SetPosition(1, holdPoint.position + transform.forward * arrowLength);
// // //         }
// // //     }

// // //     void ThrowPillowStraight()
// // //     {
// // //         // 1. 生成枕头（无需设置父物体，因为我们要它独立飞行）
// // //         GameObject pillow = Instantiate(pillowPrefab, holdPoint.position, holdPoint.rotation);

// // //         Rigidbody rb = pillow.GetComponent<Rigidbody>();
// // //         if (rb != null)
// // //         {
// // //             // [关键步] 因为你要求几乎是直线，我们需要克服默认重力的下拉
// // //             // 所以不仅给它向前的速度，还可以把它的重力设小点，让它看起来是被‘弹射’出去的。
// // //             rb.useGravity = false; // 先关掉重力，实现完全直线
            
// // //             // 赋予强力向前的直线速度
// // //             rb.velocity = transform.forward * throwSpeed;
// // //         }

// // //         // 可以在这里通知别的类（比如玩家Hp模块）说我发射了
// // //     }
// // // }
// // using UnityEngine;

// // [RequireComponent(typeof(LineRenderer))]
// // public class ArcAimThrow : MonoBehaviour
// // {
// //     [Header("引用配置")]
// //     [Tooltip("拖入你的‘枕头’预制体")]
// //     public GameObject pillowPrefab; 
// //     [Tooltip("枕头生成的位置（如右手）")]
// //     public Transform holdPoint;     

// //     [Header("发射配置 (核心手感点)")]
// //     [Tooltip("水平飞出的初速度")]
// //     public float throwSpeed = 25f; 
// //     [Tooltip("向上抛起的力量（值越大，弧线越高）")]
// //     public float upForce = 8f;

// //     [Header("方向指示箭头")]
// //     [Tooltip("指示箭头的长度")]
// //     public float arrowLength = 2f;

// //     private LineRenderer aimArrow;

// //     void Start()
// //     {
// //         aimArrow = GetComponent<LineRenderer>();
// //         // 初始化箭头样式
// //         aimArrow.positionCount = 2;
// //         aimArrow.startWidth = 0.05f;
// //         aimArrow.endWidth = 0.05f; 
// //         aimArrow.useWorldSpace = true; 
        
// //         // 给箭头加个颜色区分（可选）
// //         aimArrow.startColor = Color.yellow;
// //         aimArrow.endColor = Color.red;
// //     }

// //     void Update()
// //     {
// //         // 1. 瞄准逻辑（实时调整朝向）
// //         AimWithMouse();

// //         // 2. 按下空格键发射
// //         if (Input.GetKeyDown(KeyCode.Space))
// //         {
// //             ThrowPillowWithArc();
// //         }
// //     }

// //     /// <summary>
// //     /// 鼠标控制角色旋转，并更新直线方向箭头
// //     /// </summary>
// //     void AimWithMouse()
// //     {
// //         Plane groundPlane = new Plane(Vector3.up, transform.position);
// //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

// //         if (groundPlane.Raycast(ray, out float distance))
// //         {
// //             Vector3 targetPoint = ray.GetPoint(distance);
// //             Vector3 direction = targetPoint - transform.position;
// //             direction.y = 0; 

// //             if (direction.sqrMagnitude > 0.01f) 
// //             {
// //                 transform.forward = direction.normalized;
// //             }

// //             // 更新指示线：起点在手部，终点在前方
// //             aimArrow.SetPosition(0, holdPoint.position);
// //             aimArrow.SetPosition(1, holdPoint.position + transform.forward * arrowLength);
// //         }
// //     }

// //     /// <summary>
// //     /// 核心逻辑：赋予向前的速度 + 向上的分量
// //     /// </summary>
// //     void ThrowPillowWithArc()
// //     {
// //         // 1. 生成枕头
// //         GameObject pillow = Instantiate(pillowPrefab, holdPoint.position, holdPoint.rotation);

// //         Rigidbody rb = pillow.GetComponent<Rigidbody>();
// //         if (rb != null)
// //         {
// //             // 2. 关键：必须开启重力，否则它会一直往天上飞不掉下来
// //             rb.useGravity = true; 

// //             // 3. 计算最终速度向量
// //             // 速度 = (平面的前进方向 * 速度) + (垂直向上的力)
// //             Vector3 finalVelocity = (transform.forward * throwSpeed) + (Vector3.up * upForce);
            
// //             // 4. 应用速度
// //             rb.velocity = finalVelocity;

// //             // 5. 让枕头的朝向初始化为飞行方向
// //             pillow.transform.forward = finalVelocity.normalized;
// //         }

// //         // 销毁处理（防止场景里枕头太多导致卡顿）
// //         Destroy(pillow, 5f);
// //     }
// // }
// // using UnityEngine;

// // [RequireComponent(typeof(LineRenderer))]
// // public class ArcAimThrow : MonoBehaviour
// // {
// //     [Header("控制开关 (按Tab切换)")]
// //     public bool isControl = false; 

// //     [Header("引用配置")]
// //     public GameObject pillowPrefab; 
// //     public Transform holdPoint;     

// //     [Header("参数配置")]
// //     public float throwSpeed = 25f; 
// //     public float upForce = 8f;
// //     public float arrowLength = 2f;

// //     private LineRenderer aimArrow;

// //     void Start()
// //     {
// //         aimArrow = GetComponent<LineRenderer>();
// //         aimArrow.positionCount = 2;
// //         aimArrow.startWidth = 0.05f;
// //         aimArrow.endWidth = 0.05f; 
// //         aimArrow.useWorldSpace = true;
// //     }

// //     void Update()
// //     {
// //         // 按 Tab 键在两个角色之间切换控制权
// //         if (Input.GetKeyDown(KeyCode.Tab))
// //         {
// //             isControl = !isControl;
// //         }

// //         // 如果当前没轮到控制这个角色，直接返回，不执行逻辑
// //         if (!isControl)
// //         {
// //             if(aimArrow.enabled) aimArrow.enabled = false;
// //             return;
// //         }

// //         if(!aimArrow.enabled) aimArrow.enabled = true;

// //         AimWithMouse();

// //         if (Input.GetKeyDown(KeyCode.Space))
// //         {
// //             ThrowPillowWithArc();
// //         }
// //     }

// //     void AimWithMouse()
// //     {
// //         Plane groundPlane = new Plane(Vector3.up, transform.position);
// //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

// //         if (groundPlane.Raycast(ray, out float distance))
// //         {
// //             Vector3 targetPoint = ray.GetPoint(distance);
// //             Vector3 direction = targetPoint - transform.position;
// //             direction.y = 0; 
// //             if (direction.sqrMagnitude > 0.01f) transform.forward = direction.normalized;

// //             if (holdPoint != null)
// //             {
// //                 aimArrow.SetPosition(0, holdPoint.position);
// //                 aimArrow.SetPosition(1, holdPoint.position + transform.forward * arrowLength);
// //             }
// //         }
// //     }

// //     void ThrowPillowWithArc()
// //     {
// //         if (pillowPrefab == null || holdPoint == null) return;
// //         GameObject pillow = Instantiate(pillowPrefab, holdPoint.position, holdPoint.rotation);
        
// //         PillowCollision pc = pillow.GetComponent<PillowCollision>();
// //         if (pc != null) pc.owner = this.gameObject; 

// //         Rigidbody rb = pillow.GetComponent<Rigidbody>();
// //         if (rb != null)
// //         {
// //             rb.useGravity = true; 
// //             rb.velocity = (transform.forward * throwSpeed) + (Vector3.up * upForce);
// //             pillow.transform.forward = rb.velocity.normalized;
// //         }
// //         Destroy(pillow, 5f);
// //     }
// // }
// using UnityEngine;

// [RequireComponent(typeof(LineRenderer))]
// public class ArcAimThrow : MonoBehaviour
// {
//     [Header("控制开关 (按Tab切换)")]
//     public bool isControl = false; 

//     [Header("引用配置")]
//     public GameObject pillowPrefab; 
//     public Transform holdPoint;     

//     [Header("参数配置")]
//     public float throwSpeed = 10f;  // 已更新为 10
//     public float upForce = 3f;      // 已更新为 3
//     public float arrowLength = 1f;  // 已更新为 1

//     private LineRenderer aimArrow;

//     void Start()
//     {
//         aimArrow = GetComponent<LineRenderer>();
//         aimArrow.positionCount = 2;
//         aimArrow.startWidth = 0.05f;
//         aimArrow.endWidth = 0.05f; 
//         aimArrow.useWorldSpace = true;
//     }

//     void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Tab))
//         {
//             isControl = !isControl;
//         }

//         if (!isControl)
//         {
//             if(aimArrow.enabled) aimArrow.enabled = false;
//             return;
//         }

//         if(!aimArrow.enabled) aimArrow.enabled = true;

//         AimWithMouse();

//         if (Input.GetKeyDown(KeyCode.Space))
//         {
//             ThrowPillowWithArc();
//         }
//     }

//     void AimWithMouse()
//     {
//         Plane groundPlane = new Plane(Vector3.up, transform.position);
//         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

//         if (groundPlane.Raycast(ray, out float distance))
//         {
//             Vector3 targetPoint = ray.GetPoint(distance);
//             Vector3 direction = targetPoint - transform.position;
//             direction.y = 0; 
//             if (direction.sqrMagnitude > 0.01f) transform.forward = direction.normalized;

//             if (holdPoint != null)
//             {
//                 aimArrow.SetPosition(0, holdPoint.position);
//                 aimArrow.SetPosition(1, holdPoint.position + transform.forward * arrowLength);
//             }
//         }
//     }

//     void ThrowPillowWithArc()
//     {
//         if (pillowPrefab == null || holdPoint == null) return;

//         // 1. 生成枕头
//         GameObject pillowObj = Instantiate(pillowPrefab, holdPoint.position, holdPoint.rotation);
        
//         // 2. 获取同学的 Pillow 脚本
//         Pillow pillowScript = pillowObj.GetComponent<Pillow>();
        
//         if (pillowScript != null)
//         {
//             // 3. 必须先调用 PickUp 激活内部状态（否则同学的 Throw 会直接 return）
//             pillowScript.PickUp(holdPoint);

//             // 4. 计算合力方向和大小
//             Vector3 combinedForce = (transform.forward * throwSpeed) + (Vector3.up * upForce);

//             // 5. 调用同学的 Throw 接口
//             // 这样会自动触发：变大/冰冻特效、物理推力、以及撞击后的扣血逻辑
//             pillowScript.Throw(combinedForce.normalized, combinedForce.magnitude);
//         }
//     }
// }