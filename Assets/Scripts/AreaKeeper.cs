using UnityEngine;

// 이동이 끝난 기체를 플레이 영역 안으로 보정
public class AreaKeeper : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer bodyRenderer;

    private Vector2 minPosition;
    private Vector2 maxPosition;
    private Vector3 lastPosition;

    // 기체 외형을 반영한 이동 한계 설정
    public void Prepare(Rect bounds)
    {
        Vector2 halfSize = bodyRenderer.bounds.extents;
        minPosition = bounds.min + halfSize;
        maxPosition = bounds.max - halfSize;
        lastPosition = transform.position;
    }

    // 기체가 움직이는 동안만 보정 실행
    public void SetRunning(bool isMoving)
    {
        enabled = isMoving;
    }

    // 다시 켜질 때 지난 위치를 지금 위치로 맞춤
    private void OnEnable()
    {
        lastPosition = transform.position;
    }

    // 모든 이동이 끝난 뒤 벽을 따라 이동 거리를 유지한 채 보정
    private void LateUpdate()
    {
        Vector3 current = transform.position;
        Vector3 moved = current - lastPosition;
        float distance = moved.magnitude;
        Vector3 clamped = ClampInside(current);
        Vector3 slid = KeepDistance(lastPosition, clamped, distance);
        Vector3 corrected = ClampInside(slid);
        transform.position = corrected;
        lastPosition = corrected;
    }

    // 영역 안으로 제한한 좌표 계산
    private Vector3 ClampInside(Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, minPosition.x, maxPosition.x);
        position.y = Mathf.Clamp(position.y, minPosition.y, maxPosition.y);
        return position;
    }

    // 벽에 막혀 줄어든 이동을 방향은 그대로 두고 원래 거리로 늘림
    private Vector3 KeepDistance(Vector3 start, Vector3 clamped, float distance)
    {
        Vector3 remain = clamped - start;
        Vector3 direction = remain.normalized;
        Vector3 offset = direction * distance;
        return start + offset;
    }
}
