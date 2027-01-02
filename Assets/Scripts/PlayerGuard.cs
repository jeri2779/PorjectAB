using UnityEngine;
using UnityEngine.Events;

// 피격 직후 무적 남은 시간 관리, 상태 변경 알림
public class PlayerGuard : MonoBehaviour
{
    private const float MinSeconds = 0.001f;

    // 피격 후 무적 지속 시간 (초)
    [SerializeField]
    [Min(MinSeconds)]
    private float guardSeconds = 1.5f;

    // 무적 시작, 종료 알림 (점멸 표시 연결)
    [SerializeField]
    private UnityEvent<bool> guardChanged;

    private float leftSeconds;
    private bool isLocked;

    public bool IsGuarded => isLocked || leftSeconds > 0f;
    public float LeftSeconds => leftSeconds;

    // 무적이 아닌 상태로 시작
    private void Awake()
    {
        enabled = false;
    }

    // 사출, 재등장 중 피격 무시 잠금 설정
    public void SetLocked(bool locked)
    {
        isLocked = locked;
    }

    // 기본 피격 무적 시간 시작
    public void StartGuard()
    {
        StartGuardFor(guardSeconds);
    }

    // 지정된 무적 시간 시작, 시작 알림 발행
    public void StartGuardFor(float seconds)
    {
        leftSeconds = seconds;
        enabled     = true;
        guardChanged.Invoke(true);
    }

    // 무적 남은 시간 갱신 호출
    private void Update()
    {
        float deltaTime = Time.deltaTime;

        TickGuard(deltaTime);
    }

    // 경과 시간만큼 남은 무적 시간 차감, 만료 시 종료
    private void TickGuard(float deltaTime)
    {
        leftSeconds -= deltaTime;

        if (leftSeconds <= 0f)
        {
            EndGuard();
        }
    }

    // 무적 종료 처리, 종료 알림 발행
    private void EndGuard()
    {
        leftSeconds = 0f;
        enabled     = false;
        guardChanged.Invoke(false);
    }
}
