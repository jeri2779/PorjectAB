using UnityEngine;
using UnityEngine.Events;

// 현재 점수 관리
public class GameScore : MonoBehaviour
{
    [SerializeField]
    private CombatLoop combatLoop;

    // 현재 점수 변경 알림 (점수 표시 연결)
    [SerializeField]
    private UnityEvent<int> scoreChanged;

    private int currentScore;

    // 격추 알림 연결
    private void Awake()
    {
        EnemyDeathRule deathRule = combatLoop.DeathRule;
        deathRule.EnemyKilled += AddScore;
    }

    // 플레이 시작 점수 0 알림
    private void Start()
    {
        scoreChanged.Invoke(currentScore);
    }

    // 격추 알림 해제
    private void OnDestroy()
    {
        EnemyDeathRule deathRule = combatLoop.DeathRule;
        deathRule.EnemyKilled -= AddScore;
    }

    // 격추된 적의 격추 점수만큼 현재 점수 증가
    private void AddScore(EnemyHitArea enemyArea)
    {
        EnemyScore enemyScore = enemyArea.EnemyScore;

        currentScore += enemyScore.KillScore;
        scoreChanged.Invoke(currentScore);
    }
}
