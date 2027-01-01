using UnityEngine;

// 기체의 벽 보정이 끝난 뒤 한 프레임의 전투 순서 호출
[DefaultExecutionOrder(1)]
public class CombatLoop : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private ShotLoop shotLoop;

    [SerializeField]
    private EnemySpawner enemySpawner;

    private readonly EnemyDeathRule deathRule = new EnemyDeathRule();
    private ShotHitRule hitRule;

    public EnemyDeathRule DeathRule => deathRule;

    // 충돌 규칙 준비, 실행 여부 알림 연결
    private void Awake()
    {
        hitRule = new ShotHitRule(playArea.Bounds);
        shotLoop.RunningChanged += SetRunning;
    }

    // 실행 여부 알림 해제
    private void OnDestroy()
    {
        shotLoop.RunningChanged -= SetRunning;
    }

    // 탄, 발사 요청, 기체 이동이 있는 동안만 실행
    private void SetRunning(bool isRunning)
    {
        enabled = isRunning;
    }

    // 한 프레임의 전투 순서 호출
    private void LateUpdate()
    {
        float deltaTime                = Time.deltaTime;
        double currentTime             = Time.timeAsDouble;
        ShotPool<ShotPattern> shotPool = shotLoop.PlayerShots;
        EnemyList enemyList            = enemySpawner.SpawnedEnemies;

        shotPool.MoveShots(deltaTime);
        hitRule.ResolveHits(shotPool, enemyList.EnemyAreas);
        deathRule.ResolveDeaths(enemyList);
        shotLoop.FireShots(currentTime);
        shotLoop.ShowShots();

        int shotCount = shotPool.Count;
        shotLoop.SyncLoop(shotCount);
    }
}
