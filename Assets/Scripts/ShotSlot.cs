using UnityEngine;

// 장착한 무기 한 칸의 탄 속도, 출발 위치, 퇴장 경계 보관
public class ShotSlot<T> where T : ShotPattern
{
    private T weaponData;
    private Vector2[] laneSpeeds;
    private Vector2[] normalOffsets;
    private Vector2[] focusOffsets;
    private Vector2[] currentOffsets;
    private Vector2[] lanePositions;
    private Rect exitLimits;

    public T Data => weaponData;
    public Vector2[] Volley => laneSpeeds;
    public Vector2[] Positions => lanePositions;
    public int Count => lanePositions.Length;
    public Rect Limits => exitLimits;

    // 무기 데이터로 한 칸 준비 (현재 Shift 상태의 위치 사용)
    public void EquipShot(T weapon, Rect area, bool focused)
    {
        weaponData = weapon;
        ShotLane[] lanes = weapon.Lanes;
        float speed = weapon.Speed;
        laneSpeeds = BuildVolley(lanes, speed);
        BuildOffsets(lanes);
        ApplyFocus(focused);
        lanePositions = new Vector2[lanes.Length];
        Sprite image = weapon.Image;
        exitLimits = GetLimits(area, image);
    }

    // 탄 줄별 속도 계산
    private Vector2[] BuildVolley(ShotLane[] lanes, float speed)
    {
        Vector2[] speeds = new Vector2[lanes.Length];
        Vector3 forward = Vector3.up * speed;

        for (int index = 0; index < lanes.Length; index++)
        {
            float angle = lanes[index].Angle;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            speeds[index] = rotation * forward;
        }

        return speeds;
    }

    // 탄 줄별 평소, 저속 출발 위치 차이 준비
    private void BuildOffsets(ShotLane[] lanes)
    {
        normalOffsets = new Vector2[lanes.Length];
        focusOffsets = new Vector2[lanes.Length];

        for (int index = 0; index < lanes.Length; index++)
        {
            ShotLane lane = lanes[index];
            normalOffsets[index] = lane.Offset;
            focusOffsets[index] = lane.FocusOffset;
        }
    }

    // 탄 그림 전체가 나갔을 때 반환할 수 있도록 중심의 이동 범위 확장
    private Rect GetLimits(Rect area, Sprite image)
    {
        Vector2 halfSize = image.bounds.extents;
        Vector2 min = area.min - halfSize;
        Vector2 max = area.max + halfSize;

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    // Shift 상태에 맞는 출발 위치 차이 선택
    public void ApplyFocus(bool focused)
    {
        if (focused)
        {
            currentOffsets = focusOffsets;
            return;
        }

        currentOffsets = normalOffsets;
    }

    // 기준점에 현재 위치 차이를 더해 탄 줄별 출발 위치 계산
    public void PlaceLanes(Vector2 center)
    {
        for (int index = 0; index < lanePositions.Length; index++)
        {
            lanePositions[index] = center + currentOffsets[index];
        }
    }

    // 탄 줄별 출발 위치를 영역 안으로 제한
    public void ClampLanes(Rect bounds)
    {
        for (int index = 0; index < lanePositions.Length; index++)
        {
            Vector2 position = lanePositions[index];
            position.x = Mathf.Clamp(position.x, bounds.xMin, bounds.xMax);
            position.y = Mathf.Clamp(position.y, bounds.yMin, bounds.yMax);
            lanePositions[index] = position;
        }
    }
}
