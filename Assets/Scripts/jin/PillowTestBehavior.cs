using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PillowTestBehavior : MonoBehaviour
{
    // 这个值会由发射器传来，保证预测线和实际下落速度完全一致
    [HideInInspector] 
    public float customGravity = 15f; 

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // 关闭默认重力，完全接管
    }

    void FixedUpdate()
    {
        // 持续施加我们自定义的向下加速度
        if (rb != null && !rb.isKinematic)
        {
            rb.AddForce(Vector3.down * customGravity, ForceMode.Acceleration);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("🎯 完美命中！枕头触发特效并销毁！");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("💥 砸到了地上或墙上。");
            // 可选：掉地上就销毁，或者留着
        }
    }
}