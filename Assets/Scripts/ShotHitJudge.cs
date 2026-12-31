using System.Collections.Generic;
using UnityEngine;

// 탄과 충돌한 적 판정
public class ShotHitJudge
{
    // 탄과 충돌한 첫 번째 적 조회 (없으면 null)
    public EnemyHitArea FindHitEnemy(IReadOnlyList<EnemyHitArea> enemyAreas, Vector2 shotCenter, float shotRadius)
    {
        for (int enemyIndex = 0; enemyIndex < enemyAreas.Count; enemyIndex++)
        {
            EnemyHitArea enemyArea = enemyAreas[enemyIndex];
            bool isTouched         = CheckTouch(enemyArea, shotCenter, shotRadius);

            if (isTouched)
            {
                return enemyArea;
            }
        }

        return null;
    }

    // 중심 거리 제곱을 두 판정 범위 합의 제곱에 비교 (제곱근 계산 생략)
    private bool CheckTouch(EnemyHitArea enemyArea, Vector2 shotCenter, float shotRadius)
    {
        Vector2 centerGap   = enemyArea.HitCenter - shotCenter;
        float touchDistance = enemyArea.HitRadius + shotRadius;
        float touchSquare   = touchDistance * touchDistance;

        return centerGap.sqrMagnitude <= touchSquare;
    }
}
