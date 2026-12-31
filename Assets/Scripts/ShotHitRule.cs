using System.Collections.Generic;
using UnityEngine;

// 적에 닿은 탄 제거
public class ShotHitRule
{
    private readonly ShotHitJudge hitJudge;

    // 플레이 영역 기준 판정 담당 준비
    public ShotHitRule(Rect playBounds)
    {
        hitJudge = new ShotHitJudge(playBounds);
    }

    // 뒤에서부터 처리해 빈자리로 옮긴 탄이 두 번 판정되지 않도록 처리
    public void ResolveHits(ShotPool shotPool, IReadOnlyList<EnemyHitArea> enemyAreas)
    {
        hitJudge.UpdateEnemies(enemyAreas);

        for (int shotIndex = shotPool.Count - 1; shotIndex >= 0; shotIndex--)
        {
            ShotPattern shotWeapon = shotPool.ShotWeapons[shotIndex];

            if (shotWeapon.CanHitEnemy)
            {
                ResolveShot(shotPool, shotIndex, shotWeapon);
            }
        }
    }

    // 탄 하나가 적에 닿았으면 제거
    private void ResolveShot(ShotPool shotPool, int shotIndex, ShotPattern shotWeapon)
    {
        Vector2 shotCenter = shotPool.Positions[shotIndex];
        float shotRadius = shotWeapon.HitRadius;
        EnemyHitArea hitEnemy = hitJudge.FindHitEnemy(shotCenter, shotRadius);

        if (hitEnemy == null)
        {
            return;
        }

        shotPool.ReturnShot(shotIndex);
    }
}
