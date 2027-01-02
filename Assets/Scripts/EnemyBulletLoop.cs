using UnityEngine;
using UnityEngine.Events;

// 격추 처리가 끝난 뒤 적 탄의 한 프레임 순서 호출
[DefaultExecutionOrder(2)]
public class EnemyBulletLoop : MonoBehaviour
{
    private const int MinCapacity = 1;

    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private EnemyList enemyList;

    // 조준탄이 향할 기체
    [SerializeField]
    private Transform playerBody;

    [SerializeField]
    private PlayerHitArea playerHitArea;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private PlayerGuard playerGuard;

    // 동시에 날아갈 수 있는 최대 적 탄 수 (발)
    [SerializeField]
    [Min(MinCapacity)]
    private int bulletCapacity = 256;

    // 최대 탄 수 알림 (적 탄 표시 준비 연결)
    [SerializeField]
    private UnityEvent<int> viewReady;

    // 이번 프레임의 탄 위치, 그림, 개수 알림 (적 탄 표시 연결)
    [SerializeField]
    private UnityEvent<Vector2[], Sprite[], int> frameReady;

    private readonly ShotPool<EnemyBulletData> bulletPool = new ShotPool<EnemyBulletData>();
    private readonly PlayerHitRule hitRule                = new PlayerHitRule();
    private EnemyFireRule fireRule;

    // 발사 규칙, 탄 보관, 탄 표시 준비
    private void Awake()
    {
        fireRule = new EnemyFireRule(bulletPool, playArea.Bounds, bulletCapacity);
        bulletPool.PreparePool(bulletCapacity);
        viewReady.Invoke(bulletCapacity);
    }

    // 이미 쏜 탄 이동, 새 탄 발사, 피격 판정, 화면 표시 순서 호출
    private void LateUpdate()
    {
        float deltaTime        = Time.deltaTime;
        double currentTime     = Time.timeAsDouble;
        Vector2 playerPosition = playerBody.position;

        bulletPool.MoveShots(deltaTime);
        fireRule.FireBullets(enemyList, playerPosition, currentTime);
        hitRule.ResolveHits(bulletPool, playerHitArea, playerHealth, playerGuard);
        frameReady.Invoke(bulletPool.Positions, bulletPool.Images, bulletPool.Count);
    }

    // 화면의 모든 적 탄 제거, 표시 갱신
    public void ClearBullets()
    {
        bulletPool.ClearShots();
        frameReady.Invoke(bulletPool.Positions, bulletPool.Images, bulletPool.Count);
    }
}
