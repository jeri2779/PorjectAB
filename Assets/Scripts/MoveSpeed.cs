using UnityEngine;

// 기체 이동 속도 결정
public sealed class MoveSpeed
{
    private readonly float moveSpeed;
    private readonly float slowSpeed;
    private readonly float tapTime;
    private readonly float fullTime;

    private float holdTime;
    private float holdSpeed;

    public bool IsStarting => holdTime < fullTime;

    // 이동 속도 설정 보관
    public MoveSpeed(float moveSpeed, float slowSpeed, float tapTime, float rampTime)
    {
        this.moveSpeed = moveSpeed;
        this.slowSpeed = slowSpeed;
        this.tapTime = tapTime;
        fullTime = tapTime + rampTime;
        holdSpeed = moveSpeed;
    }

    // 연타 구간 이후에 적용할 속도 설정
    public void SetFocus(bool isFocusing)
    {
        if (isFocusing)
        {
            holdSpeed = slowSpeed;
            return;
        }

        holdSpeed = moveSpeed;
    }

    // 최고 속도에 도달할 때까지 시간 누적
    public void UpdateHold(float deltaTime)
    {
        if (IsStarting)
        {
            holdTime += deltaTime;
        }
    }

    // 입력 유지 시간 초기화
    public void ResetHold()
    {
        holdTime = 0f;
    }

    // 연타 구간에는 정지, 이후에는 유지 속도까지 가속
    public float GetSpeed()
    {
        if (!IsStarting)
        {
            return holdSpeed;
        }

        float ratio = Mathf.InverseLerp(tapTime, fullTime, holdTime);
        return holdSpeed * ratio;
    }
}
