using System;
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

    private MoveSpeed speedControl;

    // 닿은 벽 방향 (위쪽은 0, 1)
    private Vector2 blockedSide;

    // 실제 이동 알림
    public event Action Moved;

    // 벽 방향 저장
    public void SetBlocked(Vector2 touchSide)
    {
        blockedSide = touchSide;
    }

    // 이동 속도 설정 전달
    private void Awake()
    {
        speedControl = new MoveSpeed(moveSpeed, slowSpeed, tapSpeed, tapTime);
    }

    // 저속 입력 구독, 초기 속도 설정
    private void OnEnable()
    {
        inputReader.FocusChanged += speedControl.SetFocus;
        speedControl.SetFocus(inputReader.IsFocusing);
    }

    // 저속 입력 구독 해제, 입력 유지 시간 초기화
    private void OnDisable()
    {
        inputReader.FocusChanged -= speedControl.SetFocus;
        speedControl.ResetHold();
    }

    // 막힌 축을 제외하고 이동
    private void Update()
    {
        Vector2 inputDirection = inputReader.MoveInput;
        Vector2 moveDirection  = DropBlockedAxis(inputDirection);
        bool hasInput = inputDirection != Vector2.zero;
        float deltaTime = Time.deltaTime;

        float currentSpeed = speedControl.GetSpeed();
        speedControl.UpdateHold(hasInput, deltaTime);
        Vector3 moveDelta = moveDirection * currentSpeed * deltaTime;

        ApplyMove(moveDelta);
    }

    // 이동량이 있을 때 위치 반영, 알림
    private void ApplyMove(Vector3 moveDelta)
    {
        float sqrDistance = moveDelta.sqrMagnitude;

        if (sqrDistance <= 0f)
        {
            return;
        }

        transform.position += moveDelta;
        Moved?.Invoke();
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
