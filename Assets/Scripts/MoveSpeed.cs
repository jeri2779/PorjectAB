// 기체 이동 속도 결정
public sealed class MoveSpeed
{
    private readonly float moveSpeed;
    private readonly float slowSpeed;
    private readonly float tapSpeed;
    private readonly float tapTime;

    private float holdTime;
    private float holdSpeed;

    // 이동 속도 설정 보관
    public MoveSpeed(float moveSpeed, float slowSpeed, float tapSpeed, float tapTime)
    {
        this.moveSpeed = moveSpeed;
        this.slowSpeed = slowSpeed;
        this.tapSpeed = tapSpeed;
        this.tapTime = tapTime;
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

    // 방향 입력 유지 시간 갱신
    public void UpdateHold(bool hasInput, float deltaTime)
    {
        if (hasInput)
        {
            holdTime += deltaTime;
            return;
        }

        holdTime = 0f;
    }

    // 입력 유지 시간 초기화
    public void ResetHold()
    {
        holdTime = 0f;
    }

    // 짧은 입력에 연타 속도 우선 적용
    public float GetSpeed()
    {
        if (holdTime < tapTime)
        {
            return tapSpeed;
        }

        return holdSpeed;
    }
}
