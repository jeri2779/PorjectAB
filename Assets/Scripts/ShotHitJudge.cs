using System.Collections.Generic;
using UnityEngine;

// 탄에 닿은 화면 안 적 판정
public class ShotHitJudge
{
    private readonly List<EnemyHitArea> visibleEnemies = new List<EnemyHitArea>();
    private readonly Rect playBounds;

    // 화면 안 판단에 쓸 플레이 영역 보관
    public ShotHitJudge(Rect playBounds)
    {
        this.playBounds = playBounds;
    }

    // 이번 프레임에 비교할 화면 안 적 갱신
    public void UpdateEnemies(IReadOnlyList<EnemyHitArea> enemyAreas)
    {
        visibleEnemies.Clear();

        for (int enemyIndex = 0; enemyIndex < enemyAreas.Count; enemyIndex++)
        {
            EnemyHitArea enemyArea = enemyAreas[enemyIndex];
            bool isVisible = CheckVisible(enemyArea);

            if (isVisible)
            {
                visibleEnemies.Add(enemyArea);
            }
        }
    }

    // 탄에 닿은 첫 번째 적 조회 (없으면 null)
    public EnemyHitArea FindHitEnemy(Vector2 shotCenter, float shotRadius)
    {
        for (int enemyIndex = 0; enemyIndex < visibleEnemies.Count; enemyIndex++)
        {
            EnemyHitArea enemyArea = visibleEnemies[enemyIndex];
            bool isTouched = CheckTouch(enemyArea, shotCenter, shotRadius);

            if (isTouched)
            {
                return enemyArea;
            }
        }

        return null;
    }

    // 판정 원을 감싼 사각형이 플레이 영역에 걸치는지 확인
    private bool CheckVisible(EnemyHitArea enemyArea)
    {
        float hitDiameter = enemyArea.HitRadius * 2f;
        Vector2 boxSize = new Vector2(hitDiameter, hitDiameter);
        Rect enemyBounds = new Rect(Vector2.zero, boxSize);
        enemyBounds.center = enemyArea.HitCenter;

        return playBounds.Overlaps(enemyBounds);
    }

    // 중심 거리 제곱을 반지름 합 제곱에 비교 (제곱근 계산 생략)
    private bool CheckTouch(EnemyHitArea enemyArea, Vector2 shotCenter, float shotRadius)
    {
        Vector2 centerGap = enemyArea.HitCenter - shotCenter;
        float touchDistance = enemyArea.HitRadius + shotRadius;
        float touchSquare = touchDistance * touchDistance;

        return centerGap.sqrMagnitude <= touchSquare;
    }
}
