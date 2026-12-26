using UnityEngine;

public class PlayArea : MonoBehaviour
{
    private const float AspectRatio = 4f / 5f;

    [SerializeField]
    private float areaHeight = 30f;

    private Rect cachedBounds;
    private bool hasBounds;

    // 플레이 영역 경계 조회
    public Rect Bounds
    {
        get
        {
            if (!hasBounds)
            {
                CacheBounds();
            }

            return cachedBounds;
        }
    }

    // 높이를 기준으로 계산한 경계 저장
    private void CacheBounds()
    {
        float areaWidth = areaHeight * AspectRatio;

        float startX = -areaWidth / 2f;
        float startY = -areaHeight / 2f;

        cachedBounds = new Rect(startX, startY, areaWidth, areaHeight);

        hasBounds = true;
    }

    // 영역 내 상대 위치를 월드 좌표로 변환
    public Vector2 GetPosition(Vector2 ratio)
    {
        Rect area = Bounds;

        return Rect.NormalizedToPoint(area, ratio);
    }

    // 경계 캐시 무효화
    private void OnValidate()
    {
        if (cachedBounds.height == areaHeight)
        {
            return;
        }

        hasBounds = false;
    }

    // 씬 뷰에 플레이 영역 경계 표시
    private void OnDrawGizmos()
    {
        Rect area = Bounds;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(area.center, area.size);
    }
}
