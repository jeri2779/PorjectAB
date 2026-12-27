using UnityEngine;

// 기체 이동 속도 결정
public sealed class MoveSpeed
{
    private readonly float moveSpeed;
    private readonly float slowSpeed;
    private readonly float rampTime;

    private float holdTime;
    private float holdSpeed;

    // 이동 속도 설정 보관
    public MoveSpeed(float moveSpeed, float slowSpeed, float rampTime)
    {
        this.moveSpeed = moveSpeed;
        this.slowSpeed = slowSpeed;
        this.rampTime = rampTime;
        holdSpeed = moveSpeed;
    }

    // 가속이 끝난 뒤 낼 목표 속도 설정
    public void SetFocus(bool isFocusing)
    {
        if (isFocusing)
        {
            holdSpeed = slowSpeed;
            return;
        }

        holdSpeed = moveSpeed;
    }

    // 입력 유지 시간 누적
    public void UpdateHold(float deltaTime)
    {
        holdTime += deltaTime;
    }

    // 입력 유지 시간 초기화
    public void ResetHold()
    {
        holdTime = 0f;
    }

    // 누른 순간 0에서 목표 속도까지 가속
    public float GetSpeed()
    {
        float ratio = Mathf.InverseLerp(0f, rampTime, holdTime);
        return holdSpeed * ratio;
    }
}
