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

    private float currentSpeed;

    // 규칙 담당이 알려 준, 지금 닿아 있는 벽 방향 (예: 위 벽 = (0, 1))
    private Vector2 blockedSide;

    // 규칙 담당이 부른다: 닿아 있는 벽 방향을 보관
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
        Vector3 moveDelta      = moveDirection * currentSpeed * Time.deltaTime;

        transform.position += moveDelta;
    }

    // 저속 입력에 따른 이동 속도 설정
    private void SetMoveSpeed(bool isFocusing)
    {
        if (isFocusing)
        {
            currentSpeed = slowSpeed;
            return;
        }

        currentSpeed = moveSpeed;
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
