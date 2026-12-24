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

    // 저속 키(왼쪽 Shift)를 누르고 있는지
    public bool IsFocusing
    {
        get
        {
            return focusAction.IsPressed();
        }
    }

    // 시작할 때 한 번: 이동 액션을 찾아 둔다
    private void Awake()
    {
        moveAction  = InputSystem.actions.FindAction(MoveActionName);
        focusAction = InputSystem.actions.FindAction(FocusActionName);
    }
}
