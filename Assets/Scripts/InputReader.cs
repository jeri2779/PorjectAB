using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 기체 조작 입력
public class InputReader : MonoBehaviour
{
    private const string MoveActionName = "Player/Move";
    private const string FocusActionName = "Player/Focus";

    private InputAction moveAction;
    private InputAction focusAction;

    public event Action<Vector2> MoveChanged;
    public event Action<bool> FocusChanged;

    // 이동, 저속 액션 조회
    public void Prepare()
    {
        moveAction = InputSystem.actions.FindAction(MoveActionName);
        focusAction = InputSystem.actions.FindAction(FocusActionName);
    }

    // 입력 변경 구독, 초기 상태 전달
    public void StartInput()
    {
        moveAction.performed += OnMoveInput;
        moveAction.canceled += OnMoveInput;
        focusAction.performed += OnFocusInput;
        focusAction.canceled += OnFocusInput;

        bool pressed = focusAction.IsPressed();
        Vector2 axis = moveAction.ReadValue<Vector2>();

        FocusChanged?.Invoke(pressed);
        MoveChanged?.Invoke(axis);
    }

    // 입력 변경 구독 해제
    public void StopInput()
    {
        moveAction.performed -= OnMoveInput;
        moveAction.canceled -= OnMoveInput;
        focusAction.performed -= OnFocusInput;
        focusAction.canceled -= OnFocusInput;
    }

    // 방향 입력 전달
    private void OnMoveInput(InputAction.CallbackContext context)
    {
        Vector2 axis = context.ReadValue<Vector2>();
        MoveChanged?.Invoke(axis);
    }

    // Shift 누름, 해제 전달
    private void OnFocusInput(InputAction.CallbackContext context)
    {
        FocusChanged?.Invoke(context.performed);
    }
}
