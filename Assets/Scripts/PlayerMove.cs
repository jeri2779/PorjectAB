using UnityEngine;

// 기체 이동 담당: 입력 방향으로 기체를 움직인다
// 벽 위치는 모르고, 규칙 담당(AreaKeeper)이 알려 준 "막힌 방향"만 안다
public class PlayerMove : MonoBehaviour
{
    // 이동 입력을 읽어 주는 입력 담당
    [SerializeField]
    private InputReader inputReader;

    // 이동 속도 (초당 유닛)
    [SerializeField]
    private float moveSpeed = 12f;

    // 저속 이동 속도 (초당 유닛, Shift를 누르는 동안)
    [SerializeField]
    private float slowSpeed = 6f;

    // 짧은 탭 속도 (초당 유닛, 3.75 = 초당 60픽셀, 누르기 시작하고 tapTime 동안)
    [SerializeField]
    private float tapSpeed = 3.75f;

    // 짧은 탭으로 보는 시간 (초, 이 시간이 지나면 꾹 누르기 속도)
    [SerializeField]
    private float tapTime = 0.05f;

    // 방향키를 누르고 있는 시간 (초, 방향키를 모두 떼면 0)
    private float holdTime;

    // 규칙 담당이 알려 준, 지금 닿아 있는 벽 방향 (예: 위 벽 = (0, 1))
    private Vector2 blockedSide;

    // 규칙 담당이 부른다: 닿아 있는 벽 방향을 보관
    public void SetBlocked(Vector2 touchSide)
    {
        blockedSide = touchSide;
    }

    // 매 프레임: 입력 방향에서 막힌 축을 빼고, 누른 시간을 센 뒤, 속도만큼 이동
    private void Update()
    {
        Vector2 inputDirection = inputReader.MoveInput;
        Vector2 moveDirection  = DropBlockedAxis(inputDirection);
        holdTime               = CountHoldTime(inputDirection);
        float currentSpeed     = PickMoveSpeed();
        Vector3 moveDelta      = moveDirection * currentSpeed * Time.deltaTime;

        transform.position += moveDelta;
    }

    // 누르기 시작한 직후는 탭 속도, Shift를 누르면 저속, 아니면 일반 속도를 돌려준다
    private float PickMoveSpeed()
    {
        bool isTapping  = holdTime <= tapTime;
        bool isFocusing = inputReader.IsFocusing;

        if (isTapping)
        {
            return tapSpeed;
        }

        if (isFocusing)
        {
            return slowSpeed;
        }

        return moveSpeed;
    }

    // 방향키를 누르고 있으면 누른 시간을 늘린 값을, 모두 떼면 0을 돌려준다
    private float CountHoldTime(Vector2 inputDirection)
    {
        bool isMoving = inputDirection != Vector2.zero;

        if (isMoving)
        {
            return holdTime + Time.deltaTime;
        }

        return 0f;
    }

    // 닿은 벽 쪽으로 미는 축을 뺀 방향을 돌려준다
    // 뺀 뒤에도 입력 길이는 유지해서, 벽에 붙어 대각선을 눌러도 속도가 줄지 않는다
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
