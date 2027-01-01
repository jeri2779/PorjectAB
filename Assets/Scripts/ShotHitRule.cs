using System.Collections.Generic;
using UnityEngine;

// 적과 충돌한 탄 처리
public class ShotHitRule
{
    private readonly ShotHitJudge hitJudge = new ShotHitJudge();
    private readonly VisibleEnemies visibleEnemies;

    // 플레이 영역 기준 화면 안 적 선별 담당 준비
    public ShotHitRule(Rect playBounds)
    {
        visibleEnemies = new VisibleEnemies(playBounds);
    }

    // 뒤에서부터 처리해 빈자리로 옮긴 탄이 두 번 판정되지 않도록 처리
    public void ResolveHits(ShotPool<ShotPattern> shotPool, IReadOnlyList<EnemyHitArea> enemyAreas)
    {
        visibleEnemies.UpdateEnemies(enemyAreas);

        for (int shotIndex = shotPool.Count - 1; shotIndex >= 0; shotIndex--)
        {
            EnemyHitArea hitEnemy = FindHitEnemy(shotPool, shotIndex);

            if (hitEnemy == null)
            {
                continue;
            }

            ApplyHit(shotPool, shotIndex, hitEnemy);
        }
    }

    // 탄 하나와 충돌한 적 조회 (없으면 null)
    private EnemyHitArea FindHitEnemy(ShotPool<ShotPattern> shotPool, int shotIndex)
    {
        Vector2 shotCenter     = shotPool.Positions[shotIndex];
        ShotPattern shotWeapon = shotPool.ShotWeapons[shotIndex];
        float shotRadius       = shotWeapon.HitRadius;

        return hitJudge.FindHitEnemy(visibleEnemies.VisibleAreas, shotCenter, shotRadius);
    }

    // 충돌한 탄의 결과 적용
    private void ApplyHit(ShotPool<ShotPattern> shotPool, int shotIndex, EnemyHitArea hitEnemy)
    {
        DamageEnemy(shotPool, shotIndex, hitEnemy);
        shotPool.ReturnShot(shotIndex);
    }

    // 탄의 피해만큼 적 체력 감소
    private void DamageEnemy(ShotPool<ShotPattern> shotPool, int shotIndex, EnemyHitArea hitEnemy)
    {
        ShotPattern shotWeapon  = shotPool.ShotWeapons[shotIndex];
        EnemyHealth enemyHealth = hitEnemy.EnemyHealth;
        enemyHealth.TakeDamage(shotWeapon.HitDamage);
    }
}
