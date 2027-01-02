using UnityEngine;

// 배열 앞쪽에 비행 중인 탄을 빈칸 없이 보관
public class ShotPool<T> where T : ShotSpec
{
    private Vector2[] shotPositions;
    private Vector2[] shotVelocities;
    private Rect[] exitBounds;
    private Sprite[] shotImages;
    private T[] shotWeapons;
    private int activeCount;

    public Vector2[] Positions => shotPositions;
    public int Count => activeCount;
    public Sprite[] Images => shotImages;
    public T[] ShotWeapons => shotWeapons;

    // 최대 탄 수만큼 저장 공간 확보
    public void PreparePool(int capacity)
    {
        shotPositions = new Vector2[capacity];
        shotVelocities = new Vector2[capacity];
        exitBounds = new Rect[capacity];
        shotImages = new Sprite[capacity];
        shotWeapons = new T[capacity];
        activeCount = 0;
    }

    // 뒤에서부터 이동해 빈자리로 옮긴 탄이 두 번 움직이지 않도록 처리
    public void MoveShots(float delta)
    {
        for (int index = activeCount - 1; index >= 0; index--)
        {
            Vector2 point = GetPosition(index, delta);
            bool outside = CheckExit(point, exitBounds[index]);

            if (outside)
            {
                ReturnShot(index);
            }
            else
            {
                SetPosition(index, point);
            }
        }
    }

    // 이번 프레임의 도착 위치 계산
    private Vector2 GetPosition(int index, float delta)
    {
        Vector2 offset = shotVelocities[index] * delta;
        return shotPositions[index] + offset;
    }

    // 영역에 남은 탄의 위치 저장
    private void SetPosition(int index, Vector2 point)
    {
        shotPositions[index] = point;
    }

    // 탄 그림이 영역에서 완전히 벗어났는지 확인
    private bool CheckExit(Vector2 point, Rect shotLimits)
    {
        bool left = point.x < shotLimits.xMin;
        bool right = point.x > shotLimits.xMax;
        bool below = point.y < shotLimits.yMin;
        bool above = point.y > shotLimits.yMax;

        return left || right || below || above;
    }

    // 마지막 활성 탄으로 빈자리 채우기
    public void ReturnShot(int index)
    {
        activeCount--;
        shotPositions[index] = shotPositions[activeCount];
        shotVelocities[index] = shotVelocities[activeCount];
        exitBounds[index] = exitBounds[activeCount];
        shotImages[index] = shotImages[activeCount];
        shotWeapons[index] = shotWeapons[activeCount];
    }

    // 비행 중인 모든 탄 제거
    public void ClearShots()
    {
        activeCount = 0;
    }

    // 한 묶음 전체가 들어갈 자리를 확인한 뒤 호출
    public void AddVolley(Vector2[] origins, Vector2[] volley, T weapon, Rect limits)
    {
        for (int index = 0; index < volley.Length; index++)
        {
            shotPositions[activeCount] = origins[index];
            shotVelocities[activeCount] = volley[index];
            exitBounds[activeCount] = limits;
            shotImages[activeCount] = weapon.Image;
            shotWeapons[activeCount] = weapon;
            activeCount++;
        }
    }
}
