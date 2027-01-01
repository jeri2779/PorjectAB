using UnityEngine;

// 테스트 씬에서 생성된 적에 경로 미리보기 연결
public class PreviewSetup : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner enemySpawner;

    [SerializeField]
    private EnemyPath enemyPath;

    [SerializeField]
    private Transform playerBody;

    [SerializeField]
    private PlayArea playArea;

    // 적 등장 목록의 첫 기체에 이동 장치 설정
    private void Start()
    {
        EnemyList enemyList    = enemySpawner.SpawnedEnemies;
        EnemyHitArea enemyArea = enemyList.EnemyAreas[0];
        GameObject enemyBody   = enemyArea.gameObject;
        PathPreview preview   = enemyBody.AddComponent<PathPreview>();

        preview.SetPreview(enemyPath, playerBody, playArea);
    }
}
