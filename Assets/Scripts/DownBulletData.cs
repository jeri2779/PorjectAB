using UnityEngine;

// 아래쪽을 중심으로 쏘는 적 탄 설정
[CreateAssetMenu(menuName = "Enemies/Down Bullet Data")]
public class DownBulletData : EnemyBulletData
{
    // 기체 위치에 상관없이 아래쪽 방향 조회
    public override Vector2 GetDirection(Vector2 enemyPosition, Vector2 playerPosition)
    {
        return Vector2.down;
    }
}
