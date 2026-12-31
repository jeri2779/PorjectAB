using System.Collections.Generic;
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

    private readonly EnemyList enemyList = new EnemyList();

    public IReadOnlyList<EnemyHitArea> EnemyAreas => enemyList.EnemyAreas;

    // 플레이 시작 직후 등장 실행
    private void Awake()
    {
        EnemyHitArea enemyArea = SpawnEnemy();
        enemyList.AddEnemy(enemyArea);
    }

    // 비율 위치에 적 생성
    private EnemyHitArea SpawnEnemy()
    {
        Vector2 spawnPosition = playArea.GetPosition(spawnRatio);

        GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        return enemyObject.GetComponent<EnemyHitArea>();
    }
}
