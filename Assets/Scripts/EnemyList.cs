using System.Collections.Generic;
using UnityEngine;

// 활성 적 목록 보관
[CreateAssetMenu(menuName = "Enemies/Enemy List")]
public class EnemyList : ScriptableObject
{
    private readonly List<EnemyHitArea> enemyAreas = new List<EnemyHitArea>();

    public IReadOnlyList<EnemyHitArea> EnemyAreas => enemyAreas;

    // 에셋 활성화 시 런타임 목록 초기화
    private void OnEnable()
    {
        enemyAreas.Clear();
    }

    // 활성 적 추가
    public void AddEnemy(EnemyHitArea enemyArea)
    {
        enemyAreas.Add(enemyArea);
    }

    // 비활성 또는 격추된 적 제거
    public void RemoveEnemy(EnemyHitArea enemyArea)
    {
        enemyAreas.Remove(enemyArea);
    }
}
