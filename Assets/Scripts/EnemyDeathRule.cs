using UnityEngine;

// 체력이 0 이하인 적 격추
public class EnemyDeathRule
{
    // 적 격추 알림 (현재 점수 연결, 구독이 없는 씬에서도 호출되므로 빈 처리로 시작)
    public event System.Action<EnemyHitArea> EnemyKilled = delegate { };

    // 뒤에서부터 확인해 목록에서 빠진 적 때문에 순서가 밀리지 않도록 처리
    public void ResolveDeaths(EnemyList enemyList)
    {
        for (int enemyIndex = enemyList.EnemyAreas.Count - 1; enemyIndex >= 0; enemyIndex--)
        {
            EnemyHitArea enemyArea  = enemyList.EnemyAreas[enemyIndex];
            EnemyHealth enemyHealth = enemyArea.EnemyHealth;

            if (enemyHealth.IsEmpty)
            {
                KillEnemy(enemyArea);
            }
        }
    }

    // 적을 비활성화해 목록에서 즉시 해제한 뒤 알림, 파괴 처리
    private void KillEnemy(EnemyHitArea enemyArea)
    {
        GameObject enemyBody = enemyArea.gameObject;

        enemyBody.SetActive(false);
        EnemyKilled(enemyArea);
        Object.Destroy(enemyBody);
    }
}
