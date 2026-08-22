using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public UnityEvent onDamage;   // 受伤时触发（可选，比如变色）

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} 受到 {amount} 伤害，剩余 {currentHealth} 生命");

        onDamage?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{gameObject.name} 死亡");
        Destroy(gameObject);
    }
}