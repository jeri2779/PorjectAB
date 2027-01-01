using UnityEngine;

// 적 탄 설정 (한 번에 쏘는 수, 각도 간격, 발사 간격)
public abstract class EnemyBulletData : ShotSpec
{
    private const int MinCount      = 1;
    private const float MinGap      = 0f;
    private const float MinInterval = 0.001f;

    // 한 번에 쏘는 탄 수 (발)
    [SerializeField]
    [Min(MinCount)]
    private int bulletCount = 1;

    // 탄 사이 각도 (도)
    [SerializeField]
    [Min(MinGap)]
    private float angleGap;

    // 발사 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float fireInterval = 1f;

    public int BulletCount => bulletCount;
    public float AngleGap => angleGap;
    public float FireInterval => fireInterval;

    // 탄 묶음의 중심 방향 조회
    public abstract Vector2 GetDirection(Vector2 enemyPosition, Vector2 playerPosition);
}
