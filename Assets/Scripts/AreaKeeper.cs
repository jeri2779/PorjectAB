using UnityEngine;

// 기체 이동 범위 제한
// 기체에 벽 방향 전달
public class AreaKeeper : MonoBehaviour
{
    // 플레이 영역
    [SerializeField]
    private PlayArea playArea;

    // 기체 그림
    [SerializeField]
    private SpriteRenderer keepTarget;

    // 기체 이동
    [SerializeField]
    private PlayerMove targetMover;

    // 기체 중심의 이동 범위
    private Vector2 minPosition;
    private Vector2 maxPosition;
    private Transform targetTransform;

    // 기체 크기를 반영해 이동 범위 계산
    private void Awake()
    {
        Rect areaBounds  = playArea.Bounds;
        Vector2 halfSize = keepTarget.bounds.extents;

        targetTransform = keepTarget.transform;
        minPosition = areaBounds.min + halfSize;
        maxPosition = areaBounds.max - halfSize;
    }

    // 기체 이동 구독, 초기 위치 보정
    private void OnEnable()
    {
        targetMover.Moved += KeepPosition;
        KeepPosition();
    }

    // 기체 이동 구독 해제
    private void OnDisable()
    {
        targetMover.Moved -= KeepPosition;
    }

    // 위치 보정, 벽 방향 전달
    private void KeepPosition()
    {
        Vector3 movedPosition = targetTransform.position;
        Vector3 keptPosition  = ClampPosition(movedPosition);
        Vector2 touchSide     = FindTouchSide(keptPosition);

        targetTransform.position = keptPosition;
        targetMover.SetBlocked(touchSide);
    }

    // 영역 안으로 위치 제한
    private Vector3 ClampPosition(Vector3 movedPosition)
    {
        Vector3 keptPosition = movedPosition;

        keptPosition.x = Mathf.Clamp(movedPosition.x, minPosition.x, maxPosition.x);
        keptPosition.y = Mathf.Clamp(movedPosition.y, minPosition.y, maxPosition.y);

        return keptPosition;
    }

    // 닿은 벽 방향 계산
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
