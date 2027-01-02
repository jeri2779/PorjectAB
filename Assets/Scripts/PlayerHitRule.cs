using UnityEngine;

// 기체 판정 원에 닿은 적 탄 판정, 피해, 무적 적용
public class PlayerHitRule
{
    private const int HitDamage = 1;

    // 무적이 아닐 때 뒤에서부터 적 탄 접촉 확인, 첫 피격 시 즉시 종료
    public void ResolveHits(ShotPool<EnemyBulletData> bulletPool, PlayerHitArea playerArea, PlayerHealth playerHealth, PlayerGuard playerGuard)
    {
        if (playerArea == null)
        {
            return;
        }

        if (playerGuard.IsGuarded)
        {
            return;
        }

        for (int bulletIndex = bulletPool.Count - 1; bulletIndex >= 0; bulletIndex--)
        {
            bool isTouched = CheckTouch(bulletPool, bulletIndex, playerArea);

            if (isTouched)
            {
                ApplyHit(bulletPool, bulletIndex, playerHealth, playerGuard);
                return;
            }
        }
    }

    // 중심 거리 제곱을 두 판정 반지름 합의 제곱에 비교 (제곱근 계산 생략)
    private bool CheckTouch(ShotPool<EnemyBulletData> bulletPool, int bulletIndex, PlayerHitArea playerArea)
    {
        Vector2 bulletCenter       = bulletPool.Positions[bulletIndex];
        EnemyBulletData bulletData = bulletPool.ShotWeapons[bulletIndex];
        Vector2 centerGap          = playerArea.HitCenter - bulletCenter;
        float touchDistance        = playerArea.HitRadius + bulletData.HitRadius;
        float touchSquare          = touchDistance * touchDistance;

        return centerGap.sqrMagnitude <= touchSquare;
    }

    // 닿은 적 탄 제거, 기체 체력 1 감소, 체력이 남았을 때만 일반 무적 시작
    private void ApplyHit(ShotPool<EnemyBulletData> bulletPool, int bulletIndex, PlayerHealth playerHealth, PlayerGuard playerGuard)
    {
        bulletPool.ReturnShot(bulletIndex);
        playerHealth.TakeDamage(HitDamage);
        StartHitGuard(playerHealth, playerGuard);
    }

    // 체력이 남았을 때만 일반 피격 무적 시작
    private void StartHitGuard(PlayerHealth playerHealth, PlayerGuard playerGuard)
    {
        if (playerHealth.IsEmpty)
        {
            return;
        }

        playerGuard.StartGuard();
    }
}
