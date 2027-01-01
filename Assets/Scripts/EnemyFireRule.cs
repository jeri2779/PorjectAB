using UnityEngine;

// 화면에 보이는 적 가운데 발사 시각이 된 적의 탄 발사
public class EnemyFireRule
{
    private readonly FanBulletAngle fanAngle = new FanBulletAngle();
    private readonly ShotExitArea exitArea   = new ShotExitArea();
    private readonly VisibleEnemies visibleEnemies;
    private readonly ShotPool<EnemyBulletData> bulletPool;
    private readonly Rect playBounds;
    private readonly int bulletCapacity;

    // 탄 보관 담당, 플레이 영역, 동시에 날아갈 수 있는 탄 수 보관
    public EnemyFireRule(ShotPool<EnemyBulletData> bulletPool, Rect playBounds, int bulletCapacity)
    {
        this.bulletPool     = bulletPool;
        this.playBounds     = playBounds;
        this.bulletCapacity = bulletCapacity;
        visibleEnemies      = new VisibleEnemies(playBounds);
    }

    // 목록에 남은 적마다 화면에 보이면 발사, 화면 밖이면 예정한 발사 취소
    public void FireBullets(EnemyList enemyList, Vector2 playerPosition, double currentTime)
    {
        for (int enemyIndex = 0; enemyIndex < enemyList.EnemyAreas.Count; enemyIndex++)
        {
            EnemyHitArea enemyArea  = enemyList.EnemyAreas[enemyIndex];
            BulletTimer bulletTimer = enemyArea.BulletTimer;
            bool isVisible          = visibleEnemies.CheckVisible(enemyArea);

            if (isVisible)
            {
                StartTimer(bulletTimer, currentTime);
                FireEnemy(enemyArea, playerPosition, currentTime);
            }
            else
            {
                bulletTimer.ClearTime();
            }
        }
    }

    // 화면에 처음 보인 프레임에 첫 발 예정
    private void StartTimer(BulletTimer bulletTimer, double currentTime)
    {
        if (bulletTimer.IsEmpty)
        {
            bulletTimer.ScheduleFirst(currentTime);
        }
    }

    // 지난 발사 시각마다 한 묶음씩 발사
    private void FireEnemy(EnemyHitArea enemyArea, Vector2 playerPosition, double currentTime)
    {
        BulletTimer bulletTimer = enemyArea.BulletTimer;

        while (bulletTimer.CheckTime(currentTime))
        {
            FireVolley(bulletTimer.BulletData, enemyArea.HitCenter, playerPosition);
            bulletTimer.AdvanceTime();
        }
    }

    // 묶음 전체가 들어갈 자리가 있을 때만 탄 추가 (모자라면 이번 묶음은 건너뜀)
    private void FireVolley(EnemyBulletData bulletData, Vector2 enemyPosition, Vector2 playerPosition)
    {
        int freeCount = bulletCapacity - bulletPool.Count;
        bool hasRoom  = freeCount >= bulletData.BulletCount;

        if (hasRoom)
        {
            Vector2 centerDirection    = bulletData.GetDirection(enemyPosition, playerPosition);
            Vector2[] bulletOrigins    = BuildOrigins(bulletData, enemyPosition);
            Vector2[] bulletVelocities = BuildSpeeds(bulletData, centerDirection);
            Rect exitLimits            = exitArea.GetLimits(playBounds, bulletData.Image);

            bulletPool.AddVolley(bulletOrigins, bulletVelocities, bulletData, exitLimits);
        }
    }

    // 탄마다 출발 위치 준비 (모두 적 중심)
    private Vector2[] BuildOrigins(EnemyBulletData bulletData, Vector2 enemyPosition)
    {
        Vector2[] bulletOrigins = new Vector2[bulletData.BulletCount];

        for (int bulletIndex = 0; bulletIndex < bulletOrigins.Length; bulletIndex++)
        {
            bulletOrigins[bulletIndex] = enemyPosition;
        }

        return bulletOrigins;
    }

    // 첫 탄의 각도에서 각도 간격만큼 차례로 돌려 탄마다 속도 계산
    private Vector2[] BuildSpeeds(EnemyBulletData bulletData, Vector2 centerDirection)
    {
        Vector2[] bulletVelocities = new Vector2[bulletData.BulletCount];
        Vector3 centerVelocity     = centerDirection * bulletData.Speed;
        float firstAngle           = fanAngle.GetFirstAngle(bulletData.BulletCount, bulletData.AngleGap);

        for (int bulletIndex = 0; bulletIndex < bulletVelocities.Length; bulletIndex++)
        {
            float bulletAngle             = firstAngle + bulletData.AngleGap * bulletIndex;
            Quaternion rotation           = Quaternion.AngleAxis(bulletAngle, Vector3.forward);
            bulletVelocities[bulletIndex] = rotation * centerVelocity;
        }

        return bulletVelocities;
    }
}
