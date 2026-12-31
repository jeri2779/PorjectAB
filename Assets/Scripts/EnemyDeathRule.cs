using UnityEngine;

// 체력이 0 이하인 적 격추
public class EnemyDeathRule
{
    // 뒤에서부터 확인해 목록에서 빠진 적 때문에 순서가 밀리지 않도록 처리
    public void ResolveDeaths(EnemyList enemyList)
    {
        for (int enemyIndex = enemyList.EnemyAreas.Count - 1; enemyIndex >= 0; enemyIndex--)
        {
            EnemyHitArea enemyArea = enemyList.EnemyAreas[enemyIndex];

            if (enemyArea.EnemyHealth.IsEmpty)
            {
                enemyList.RemoveEnemy(enemyArea);
                Object.Destroy(enemyArea.gameObject);
            }
        }
    }
}
