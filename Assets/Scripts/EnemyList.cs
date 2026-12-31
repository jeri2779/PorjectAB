using System.Collections.Generic;

// 등장한 적 보관
public class EnemyList
{
    private readonly List<EnemyHitArea> enemyAreas = new List<EnemyHitArea>();

    public IReadOnlyList<EnemyHitArea> EnemyAreas => enemyAreas;

    // 등장한 적 추가
    public void AddEnemy(EnemyHitArea enemyArea)
    {
        enemyAreas.Add(enemyArea);
    }

    // 격추된 적 제거
    public void RemoveEnemy(EnemyHitArea enemyArea)
    {
        enemyAreas.Remove(enemyArea);
    }
}
