using System.Collections.Generic;
using UnityEngine;

// 화면 안 적 선별
public class VisibleEnemies
{
    private readonly List<EnemyHitArea> visibleAreas = new List<EnemyHitArea>();
    private readonly Rect playBounds;

    public IReadOnlyList<EnemyHitArea> VisibleAreas => visibleAreas;

    // 화면 안 판단에 쓸 플레이 영역 보관
    public VisibleEnemies(Rect playBounds)
    {
        this.playBounds = playBounds;
    }

    // 이번 프레임에 화면 안에 있는 적으로 갱신
    public void UpdateEnemies(IReadOnlyList<EnemyHitArea> enemyAreas)
    {
        visibleAreas.Clear();

        for (int enemyIndex = 0; enemyIndex < enemyAreas.Count; enemyIndex++)
        {
            EnemyHitArea enemyArea = enemyAreas[enemyIndex];
            bool isVisible         = CheckVisible(enemyArea);

            if (isVisible)
            {
                visibleAreas.Add(enemyArea);
            }
        }
    }

    // 적 판정 범위를 감싼 사각형이 플레이 영역에 걸치는지 확인
    private bool CheckVisible(EnemyHitArea enemyArea)
    {
        float hitDiameter  = enemyArea.HitRadius * 2f;
        Vector2 boxSize    = new Vector2(hitDiameter, hitDiameter);
        Rect enemyBounds   = new Rect(Vector2.zero, boxSize);
        enemyBounds.center = enemyArea.HitCenter;

        return playBounds.Overlaps(enemyBounds);
    }
}
