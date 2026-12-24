using UnityEngine;

// 규칙 담당(심판): 기체가 플레이 영역 밖으로 나가지 못하게 막는 규칙
// 기체가 움직인 뒤(LateUpdate) 위치를 영역 안으로 되돌리고, 닿은 벽 방향을 기체에 알린다
public class AreaKeeper : MonoBehaviour
{
    // 벽 위치를 알려 주는 플레이 영역
    [SerializeField]
    private PlayArea playArea;

    // 영역 안에 둘 대상의 그림 (위치, 크기를 읽는 데 씀)
    [SerializeField]
    private SpriteRenderer keepTarget;

    // 닿은 벽 방향을 알려 줄 대상의 이동 담당
    [SerializeField]
    private PlayerMove targetMover;

    // 대상 중심이 갈 수 있는 범위의 왼쪽 아래, 오른쪽 위 끝
    private Vector2 minPosition;
    private Vector2 maxPosition;

    // 시작할 때 한 번: 벽에서 대상 절반 크기만큼 안쪽을 이동 범위로 계산
    private void Awake()
    {
        Rect areaBounds  = playArea.Bounds;
        Vector2 halfSize = keepTarget.bounds.extents;

        minPosition = areaBounds.min + halfSize;
        maxPosition = areaBounds.max - halfSize;
    }

    // 매 프레임, 모든 이동이 끝난 뒤: 위치 되돌리기, 닿은 벽 알리기
    private void LateUpdate()
    {
        Transform targetTransform = keepTarget.transform;
        Vector3 movedPosition     = targetTransform.position;
        Vector3 keptPosition      = ClampPosition(movedPosition);
        Vector2 touchSide         = FindTouchSide(keptPosition);

        targetTransform.position = keptPosition;
        targetMover.SetBlocked(touchSide);
    }

    // 움직인 위치를 이동 범위 안으로 맞춘 위치를 돌려준다
    private Vector3 ClampPosition(Vector3 movedPosition)
    {
        Vector3 keptPosition = movedPosition;

        keptPosition.x = Mathf.Clamp(movedPosition.x, minPosition.x, maxPosition.x);
        keptPosition.y = Mathf.Clamp(movedPosition.y, minPosition.y, maxPosition.y);

        return keptPosition;
    }

    // 범위 끝에 닿은 벽 방향을 돌려준다 (예: 위 벽 = (0, 1), 닿은 벽 없음 = (0, 0))
    private Vector2 FindTouchSide(Vector3 keptPosition)
    {
        Vector2 touchSide = Vector2.zero;

        if (keptPosition.x >= maxPosition.x)
        {
            touchSide += Vector2.right;
        }

        if (keptPosition.x <= minPosition.x)
        {
            touchSide += Vector2.left;
        }

        if (keptPosition.y >= maxPosition.y)
        {
            touchSide += Vector2.up;
        }

        if (keptPosition.y <= minPosition.y)
        {
            touchSide += Vector2.down;
        }

        return touchSide;
    }
}
