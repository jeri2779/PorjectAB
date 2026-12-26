using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 입력 담당: 프로젝트 입력 설정(InputSystem_Actions)의 액션 값을 읽어 다른 스크립트에 넘긴다
public class InputReader : MonoBehaviour
{
    // 입력 설정에서 찾을 이동 액션 이름 ("액션맵/액션")
    private const string MoveActionName = "Player/Move";

    // 입력 설정에서 찾을 저속 액션 이름 ("액션맵/액션")
    private const string FocusActionName = "Player/Focus";

    private InputAction moveAction;
    private InputAction focusAction;

    // 이동 방향 (키보드 대각선은 입력 설정이 길이 1로 맞춰 준다)
    public Vector2 MoveInput
    {
        get
        {
            return moveAction.ReadValue<Vector2>();
        }
    }

    // 저속 입력 상태
    public bool IsFocusing { get; private set; }

    // 저속 입력 변경 알림
    public event Action<bool> FocusChanged;

    // 이동, 저속 액션 조회
    private void Awake()
    {
        moveAction  = InputSystem.actions.FindAction(MoveActionName);
        focusAction = InputSystem.actions.FindAction(FocusActionName);
    }

    // 저속 입력 연결, 현재 상태 반영
    private void OnEnable()
    {
        focusAction.performed += OnFocusInput;
        focusAction.canceled += OnFocusInput;

        bool isPressed = focusAction.IsPressed();
        SetFocus(isPressed);
    }

    // 저속 입력 연결 해제
    private void OnDisable()
    {
        focusAction.performed -= OnFocusInput;
        focusAction.canceled -= OnFocusInput;
    }

    // 저속 키 누름, 해제 처리
    private void OnFocusInput(InputAction.CallbackContext context)
    {
        SetFocus(context.performed);
    }

    // 변경된 저속 상태 저장 후 전달
    private void SetFocus(bool isFocusing)
    {
        if (IsFocusing == isFocusing)
        {
            return;
        }

        IsFocusing = isFocusing;
        FocusChanged?.Invoke(isFocusing);
    }
}
