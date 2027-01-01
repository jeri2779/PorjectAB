using UnityEngine;

// 테스트 씬에 놓인 적을 적 목록에 등록
public class TestEnemySetup : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner enemySpawner;

    // 씬에 직접 놓은 적 (개수는 테스트마다 다름)
    [SerializeField]
    private EnemyHitArea[] sceneEnemies;

    // 놓인 적을 차례로 등록
    private void Start()
    {
        EnemyList enemyList = enemySpawner.SpawnedEnemies;

        for (int enemyIndex = 0; enemyIndex < sceneEnemies.Length; enemyIndex++)
        {
            enemyList.AddEnemy(sceneEnemies[enemyIndex]);
        }
    }
}
