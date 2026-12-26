using UnityEngine;

// 기체 이동
// AreaKeeper에서 전달한 방향으로 이동 제한
public class PlayerMove : MonoBehaviour
{
    // 이동 입력
    [SerializeField]
    private InputReader inputReader;

    // 일반 속도 (유닛/초)
    [SerializeField]
    private float moveSpeed = 12f;

    // 저속 (유닛/초)
    [SerializeField]
    private float slowSpeed = 6f;

    // 연타 속도 (유닛/초)
    [SerializeField]
    private float tapSpeed = 3.75f;

    // 연타 속도 적용 시간 (초)
    [SerializeField]
    private float tapTime = 0.05f;

    private float holdTime;
    private float holdSpeed;

    // 닿은 벽 방향 (위쪽은 0, 1)
    private Vector2 blockedSide;

    // 벽 방향 저장
    public void SetBlocked(Vector2 touchSide)
    {
        blockedSide = touchSide;
    }

    // 저속 입력 구독, 초기 속도 설정
    private void OnEnable()
    {
        inputReader.FocusChanged += SetMoveSpeed;
        SetMoveSpeed(inputReader.IsFocusing);
    }

    // 저속 입력 구독 해제
    private void OnDisable()
    {
        inputReader.FocusChanged -= SetMoveSpeed;
    }

    // 막힌 축을 제외하고 이동
    private void Update()
    {
        Vector2 inputDirection = inputReader.MoveInput;
        Vector2 moveDirection  = DropBlockedAxis(inputDirection);
        holdTime               = CountHoldTime(inputDirection);
        float currentSpeed     = PickMoveSpeed();
        Vector3 moveDelta      = moveDirection * currentSpeed * Time.deltaTime;

        transform.position += moveDelta;
    }

    // 저속 입력에 따른 이동 속도 설정
    private void SetMoveSpeed(bool isFocusing)
    {
        if (isFocusing)
        {
            holdSpeed = slowSpeed;
            return;
        }

        holdSpeed = moveSpeed;
    }

    // 짧은 입력에 연타 속도 우선 적용
    private float PickMoveSpeed()
    {
        if (holdTime <= tapTime)
        {
            return tapSpeed;
        }

        return holdSpeed;
    }

    // 방향 입력 유지 시간 계산
    private float CountHoldTime(Vector2 inputDirection)
    {
        bool isMoving = inputDirection != Vector2.zero;

        if (isMoving)
        {
            return holdTime + Time.deltaTime;
        }

        return 0f;
    }

    // 벽을 향한 입력 제거
    // 벽을 따라 이동할 때 속도 유지
    private Vector2 DropBlockedAxis(Vector2 inputDirection)
    {
        Vector2 freeDirection = inputDirection;
        bool pushWallX        = inputDirection.x * blockedSide.x > 0f;
        bool pushWallY        = inputDirection.y * blockedSide.y > 0f;

        if (pushWallX)
        {
            freeDirection.x = 0f;
        }

        if (pushWallY)
        {
            freeDirection.y = 0f;
        }

        float inputLength     = inputDirection.magnitude;
        Vector2 unitDirection = freeDirection.normalized;

        return unitDirection * inputLength;
    }
}
