using UnityEngine;

// 기체 이동 범위, 벽 접촉 관리
public sealed class AreaKeeper
{
    private readonly Vector2 minPosition;
    private readonly Vector2 maxPosition;

    private Vector2 inputAxis;
    private Vector2 blockedSide;
    private Vector2 moveAxis;

    public bool HasInput => inputAxis != Vector2.zero;
    public bool CanMove => moveAxis != Vector2.zero;

    // 기체 외형을 반영한 이동 한계 설정
    public AreaKeeper(Rect bounds, Vector2 halfSize)
    {
        minPosition = bounds.min + halfSize;
        maxPosition = bounds.max - halfSize;
    }

    // 원래 방향 입력 보관
    public void SetInput(Vector2 axis)
    {
        if (axis == inputAxis)
        {
            return;
        }

        inputAxis = axis;
        UpdateAxis();
    }

    // 접촉한 벽이 바뀔 때 이동 방향 갱신
    public void SetContact(Vector2 position)
    {
        Vector2 side = Vector2.zero;

        if (position.x >= maxPosition.x)
        {
            side.x = 1f;
        }
        else if (position.x <= minPosition.x)
        {
            side.x = -1f;
        }

        if (position.y >= maxPosition.y)
        {
            side.y = 1f;
        }
        else if (position.y <= minPosition.y)
        {
            side.y = -1f;
        }

        if (side == blockedSide)
        {
            return;
        }

        blockedSide = side;
        UpdateAxis();
    }

    // 벽을 향하는 성분만 제거하고 입력 세기 유지
    private void UpdateAxis()
    {
        moveAxis = inputAxis;
        bool blockX = inputAxis.x * blockedSide.x > 0f;
        bool blockY = inputAxis.y * blockedSide.y > 0f;

        if (blockX)
        {
            moveAxis.x = 0f;
        }

        if (blockY)
        {
            moveAxis.y = 0f;
        }

        if ((blockX || blockY) && CanMove)
        {
            float length = inputAxis.magnitude;
            Vector2 direction = moveAxis.normalized;
            moveAxis = direction * length;
        }
    }

    // 영역 안으로 제한한 최종 좌표 계산
    public Vector3 GetPosition(Vector3 current, float distance)
    {
        Vector3 offset = moveAxis * distance;
        Vector3 next = current + offset;

        next.x = Mathf.Clamp(next.x, minPosition.x, maxPosition.x);
        next.y = Mathf.Clamp(next.y, minPosition.y, maxPosition.y);

        return next;
    }
}
