using UnityEngine;

// 탄이 사라지는 경계 계산
public class ShotExitArea
{
    // 탄 그림 전체가 나갔을 때 사라지도록 중심의 이동 범위 확장
    public Rect GetLimits(Rect area, Sprite image)
    {
        Vector2 halfSize = image.bounds.extents;
        Vector2 min = area.min - halfSize;
        Vector2 max = area.max + halfSize;

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
}
