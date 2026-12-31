using UnityEngine;

// 플레이 시작 시 적 1마리 등장
public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private GameObject enemyPrefab;

    // 플레이 영역 안 등장 위치 (왼쪽 아래 0, 오른쪽 위 1)
    [SerializeField]
    private Vector2 spawnRatio;

    // 플레이 시작 직후 등장 실행
    private void Awake()
    {
        SpawnEnemy();
    }

    // 비율 위치에 적 생성
    private void SpawnEnemy()
    {
        Vector2 spawnPosition = playArea.GetPosition(spawnRatio);

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
