using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// 기체 이동
public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer bodyRenderer;

    // 일반 속도 (유닛/초)
    [SerializeField]
    private float moveSpeed = 12f;

    // 저속 (유닛/초)
    [SerializeField]
    private float slowSpeed = 6f;

    // 한 번 누를 때 이동 거리 (유닛, 0.0625 = 1픽셀)
    [SerializeField]
    private float tapDistance = 0.0625f;

    // 첫 이동 후 정지 시간 (초)
    [SerializeField]
    private float tapTime = 0.1f;

    // 정지 후 최고 속도까지 가속 시간 (초)
    [SerializeField]
    private float rampTime = 0.1f;

    // Shift 상태 변경 알림 (판정점 표시 연결)
    [SerializeField]
    private UnityEvent<bool> focusChanged;

    private MoveSpeed speedControl;
    private AreaKeeper area;

    // 이동 속도, 기체 이동 범위 준비
    public void Prepare(Rect bounds)
    {
        Vector2 halfSize = bodyRenderer.bounds.extents;
        speedControl = new MoveSpeed(moveSpeed, slowSpeed, tapTime, rampTime);
        area = new AreaKeeper(bounds, halfSize);
    }

    // 초기 배치 또는 위치 재설정 후 벽 접촉 복원
    public void SyncContact()
    {
        ApplyMove(0f);
        SetMoveEnabled();
    }

    // Player Input 방향 입력 수신 (누르기 시작 단계 제외)
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            return;
        }

        Vector2 axis = context.ReadValue<Vector2>();
        SetMove(axis);
    }

    // Player Input Shift 입력 수신 (누르기 시작 단계 제외)
    public void OnFocus(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            return;
        }

        bool pressed = context.performed;
        SetFocus(pressed);
        focusChanged.Invoke(pressed);
    }

    // 방향 입력에 따른 이동 시작, 정지
    public void SetMove(Vector2 axis)
    {
        if (axis == Vector2.zero)
        {
            StopMove();
            return;
        }

        bool isNewInput = !area.HasInput;
        area.SetInput(axis);

        // 누른 순간 한 번만 이동
        if (isNewInput)
        {
            ApplyMove(tapDistance);
        }

        SetMoveEnabled();
    }

    // 연타 구간 이후 저속 적용 여부 설정
    public void SetFocus(bool pressed)
    {
        speedControl.SetFocus(pressed);
    }

    // 입력 해제 시 연타 시간 초기화
    public void StopMove()
    {
        area.SetInput(Vector2.zero);
        speedControl.ResetHold();
        enabled = false;
    }

    // 이동 반복 활성화 여부 설정
    private void SetMoveEnabled()
    {
        if (area.CanMove)
        {
            enabled = true;
            return;
        }

        if (!area.HasInput)
        {
            enabled = false;
            return;
        }

        // 벽에 막혀도 가속이 끝날 때까지 시간 누적
        enabled = speedControl.IsStarting;
    }

    // 이동 시간 전달
    private void Update()
    {
        float deltaTime = Time.deltaTime;
        StepMove(deltaTime);
    }

    // 이동 거리 계산, 연타 시간 갱신
    private void StepMove(float deltaTime)
    {
        if (deltaTime <= 0f)
        {
            return;
        }

        if (area.CanMove)
        {
            float speed = speedControl.GetSpeed();
            float distance = speed * deltaTime;
            ApplyMove(distance);
        }

        speedControl.UpdateHold(deltaTime);

        if (!area.CanMove && !speedControl.IsStarting)
        {
            enabled = false;
        }
    }

    // 최종 위치 적용, 벽 접촉 갱신
    private void ApplyMove(float distance)
    {
        Vector3 current = transform.position;
        Vector3 next = area.GetPosition(current, distance);

        if (!next.Equals(current))
        {
            transform.position = next;
        }

        area.SetContact(next);
    }
}
