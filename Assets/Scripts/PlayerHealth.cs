using System;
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

    // 체력 소진 알림 (재등장 흐름 연결, 구독이 없는 씬에서도 호출되므로 빈 처리로 시작)
    public event Action HealthEmpty = delegate { };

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
        NotifyEmpty();
    }

    // 체력을 최대 체력으로 복구, 변경 알림
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        healthChanged.Invoke(currentHealth);
    }

    // 체력이 0이 되면 소진 알림 발행
    private void NotifyEmpty()
    {
        if (IsEmpty)
        {
            HealthEmpty();
        }
    }
}
