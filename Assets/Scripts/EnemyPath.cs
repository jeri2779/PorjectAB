using System.Collections.Generic;
using UnityEngine;

// 적 이동 경로 1개 (여러 적이 함께 사용)
[CreateAssetMenu(menuName = "Enemies/Enemy Path")]
public class EnemyPath : ScriptableObject
{
    // 시작점 (플레이 영역 왼쪽 아래 0, 오른쪽 위 1, 영역 밖은 0 미만 또는 1 초과)
    [SerializeField]
    private Vector2 startRatio;

    // 순서대로 진행할 이동 단계 목록
    [SerializeReference]
    private List<PathStep> pathSteps = new List<PathStep>();

    public Vector2 StartRatio => startRatio;
    public int StepCount => pathSteps.Count;

    // 순서에 해당하는 이동 단계 조회
    public PathStep GetStep(int stepIndex)
    {
        return pathSteps[stepIndex];
    }
}
