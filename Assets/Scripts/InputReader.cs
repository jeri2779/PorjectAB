using UnityEngine;
using UnityEngine.InputSystem;

// 기체 조작 입력
public class InputReader : MonoBehaviour
{
    // 이동 액션 이름
    private const string MoveActionName = "Player/Move";

    // 저속 액션 이름
    private const string FocusActionName = "Player/Focus";

    private InputAction moveAction;
    private InputAction focusAction;

    // 입력 설정에서 대각선 방향 정규화
    public Vector2 MoveInput
    {
        get
        {
            return moveAction.ReadValue<Vector2>();
        }
    }

    // 왼쪽 Shift 입력 여부
    public bool IsFocusing
    {
        get
        {
            return focusAction.IsPressed();
        }
    }

    // 이동, 저속 액션 조회
    private void Awake()
    {
        moveAction  = InputSystem.actions.FindAction(MoveActionName);
        focusAction = InputSystem.actions.FindAction(FocusActionName);
    }
}
