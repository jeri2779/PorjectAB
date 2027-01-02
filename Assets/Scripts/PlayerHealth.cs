using UnityEngine;
using UnityEngine.Events;

// 플레이어 기체의 현재 체력 보관, 변경 알림
public class PlayerHealth : MonoBehaviour
{
    private const int MinHealth = 1;

    // 시작 시 최대 체력
    [SerializeField]
    [Min(MinHealth)]
    private int maxHealth = 3;

    // 현재 체력 변경 알림 (외부 표시 연결)
    [SerializeField]
    private UnityEvent<int> healthChanged;

    private int currentHealth;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsEmpty => currentHealth <= 0;

    // 플레이 시작 시 최대 체력으로 초기화
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // 시작 체력 알림 발행
    private void Start()
    {
        healthChanged.Invoke(currentHealth);
    }

    // 맞은 피해만큼 체력 감소, 변경 알림
    public void TakeDamage(int hitDamage)
    {
        int nextHealth = currentHealth - hitDamage;
        currentHealth  = Mathf.Max(0, nextHealth);
        healthChanged.Invoke(currentHealth);
    }
}
