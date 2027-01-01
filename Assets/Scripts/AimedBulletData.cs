using UnityEngine;

// 쏘는 순간의 기체 쪽을 중심으로 쏘는 적 탄 설정
[CreateAssetMenu(menuName = "Enemies/Aimed Bullet Data")]
public class AimedBulletData : EnemyBulletData
{
    // 적에서 기체로 향하는 방향 조회
    public override Vector2 GetDirection(Vector2 enemyPosition, Vector2 playerPosition)
    {
        Vector2 playerOffset = playerPosition - enemyPosition;

        return playerOffset.normalized;
    }
}
