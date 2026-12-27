using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// 기체 이동
public class PlayerMove : MonoBehaviour
{
    // 가속 시간 하한 (초, 0이면 기체가 움직이지 않음)
    private const float MinRampTime = 0.01f;

    // 일반 속도 (유닛/초)
    [SerializeField]
    private float moveSpeed = 12f;

    // 저속 (유닛/초)
    [SerializeField]
    private float slowSpeed = 6f;

    // 누른 순간부터 최고 속도까지 가속 시간 (초)
    [SerializeField]
    [Min(MinRampTime)]
    private float rampTime = 0.1f;

    // Shift 상태 변경 알림 (판정점 표시 연결)
    [SerializeField]
    private UnityEvent<bool> focusChanged;

    // 이동 시작, 정지 알림 (경계 규칙 연결, 구독 해제 뒤에도 호출되므로 빈 처리로 시작)
    public event Action<bool> MoveChanged = delegate { };

    private MoveSpeed speedControl;
    private Vector2 moveAxis;

    // 이동 속도 준비
    private void Awake()
    {
        speedControl = new MoveSpeed(moveSpeed, slowSpeed, rampTime);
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

        moveAxis = axis;
        enabled = true;
        MoveChanged(true);
    }

    // 저속 적용 여부 설정
    public void SetFocus(bool pressed)
    {
        speedControl.SetFocus(pressed);
    }

    // 입력 해제 시 입력 유지 시간 초기화
    public void StopMove()
    {
        speedControl.ResetHold();
        enabled = false;
        MoveChanged(false);
    }

    // 이동 시간 전달
    private void Update()
    {
        float deltaTime = Time.deltaTime;
        StepMove(deltaTime);
    }

    // 입력 유지 시간 갱신, 입력 방향으로 이동
    private void StepMove(float deltaTime)
    {
        speedControl.UpdateHold(deltaTime);
        float speed = speedControl.GetSpeed();
        float distance = speed * deltaTime;
        Vector3 offset = moveAxis * distance;
        Vector3 current = transform.position;
        Vector3 next = current + offset;
        transform.position = next;
    }
}
