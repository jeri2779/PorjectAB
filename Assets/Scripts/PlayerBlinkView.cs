using UnityEngine;

// 무적 중 기체 점멸 표시, 종료 직전 점멸 가속
public class PlayerBlinkView : MonoBehaviour
{
    private const float MinInterval = 0.01f;
    private const float MinWarn     = 0f;
    private const float MinScale    = 0.1f;

    [SerializeField]
    private SpriteRenderer bodyRenderer;

    [SerializeField]
    private PlayerGuard playerGuard;

    // 기본 점멸 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float blinkInterval = 0.1f;

    // 무적 종료 직전 가속 시작 구간 (초)
    [SerializeField]
    [Min(MinWarn)]
    private float warnSeconds = 0.6f;

    // 가속 구간의 점멸 간격 배율
    [SerializeField]
    [Min(MinScale)]
    private float warnScale = 0.5f;

    private float elapsedSeconds;

    // 평소에는 점멸 갱신 정지
    private void Awake()
    {
        enabled = false;
    }

    // 무적 시작, 종료에 맞춰 점멸 켜기, 정상 표시 복귀
    public void SetBlinking(bool isActive)
    {
        elapsedSeconds = 0f;
        enabled        = isActive;
        ApplyVisible(isActive);
    }

    // 무적 중 점멸 간격에 맞춰 표시 전환 호출
    private void Update()
    {
        float deltaTime    = Time.deltaTime;
        float stepInterval = GetInterval();

        StepBlink(deltaTime, stepInterval);
    }

    // 시작 직후 숨김으로 점멸 개시, 종료 시 정상 표시 복귀
    private void ApplyVisible(bool isActive)
    {
        bodyRenderer.enabled = !isActive;
    }

    // 남은 무적 시간이 예고 구간 이내면 가속 간격 조회
    private float GetInterval()
    {
        float leftSeconds = playerGuard.LeftSeconds;

        if (leftSeconds <= warnSeconds)
        {
            return blinkInterval * warnScale;
        }

        return blinkInterval;
    }

    // 누적 시간이 간격에 도달하면 기체 표시 전환
    private void StepBlink(float deltaTime, float stepInterval)
    {
        elapsedSeconds += deltaTime;

        if (elapsedSeconds >= stepInterval)
        {
            ToggleSprite();
        }
    }

    // 기체 표시 상태 반전, 누적 시간 초기화
    private void ToggleSprite()
    {
        elapsedSeconds       = 0f;
        bool nextVisible     = !bodyRenderer.enabled;
        bodyRenderer.enabled = nextVisible;
    }
}
