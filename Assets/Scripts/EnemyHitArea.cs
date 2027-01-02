using UnityEngine;

// 적 1마리의 충돌 판정 원 제공, 활성 목록 등록
public class EnemyHitArea : MonoBehaviour
{
    private const float MinRadius = 0.001f;

    // 충돌 판정에 쓰는 적 반지름 (유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius = 0.5f;

    [SerializeField]
    private EnemyList enemyList;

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

    // 적 활성화 시 활성 적 목록에 등록
    private void OnEnable()
    {
        enemyList.AddEnemy(this);
    }

    // 적 비활성화 또는 파괴 시 활성 적 목록에서 해제
    private void OnDisable()
    {
        enemyList.RemoveEnemy(this);
    }
}
