using UnityEngine;

// 적 1마리의 충돌 판정 원 제공
public class EnemyHitArea : MonoBehaviour
{
    private const float MinRadius = 0.001f;

    // 충돌 판정에 쓰는 적 반지름 (유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius = 0.5f;

    [SerializeField]
    private EnemyHealth enemyHealth;

    [SerializeField]
    private EnemyScore enemyScore;

    [SerializeField]
    private BulletTimer bulletTimer;

    public Vector2 HitCenter => transform.position;
    public float HitRadius => hitRadius;
    public EnemyHealth EnemyHealth => enemyHealth;
    public EnemyScore EnemyScore => enemyScore;
    public BulletTimer BulletTimer => bulletTimer;
}
