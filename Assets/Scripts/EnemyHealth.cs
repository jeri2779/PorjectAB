using UnityEngine;

// 적 1마리의 체력 보관
public class EnemyHealth : MonoBehaviour
{
    private const int MinHealth = 1;

    // 등장할 때의 체력
    [SerializeField]
    [Min(MinHealth)]
    private int maxHealth = 10;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public bool IsEmpty => currentHealth <= 0;

    // 등장할 때 체력 채우기
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // 맞은 피해만큼 체력 감소
    public void TakeDamage(int hitDamage)
    {
        currentHealth -= hitDamage;
    }
}
