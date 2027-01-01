using System;
using UnityEngine;

// 도착점이 있는 이동 단계의 공통 부분
[Serializable]
public abstract class PointStep : PathStep
{
    // 도착점 (플레이 영역 왼쪽 아래 0, 오른쪽 위 1, 영역 밖은 0 미만 또는 1 초과)
    [SerializeField]
    private Vector2 targetRatio;

    // 도착점을 한 번 변환해 담은 상태 조회
    public override StepState GetStartState(StepState stepState, StepInput stepInput)
    {
        Vector2 targetPosition = GetTarget(stepInput.AreaBounds);

        return stepState.GetTargetState(targetPosition);
    }

    // 시작 위치, 도착점 사이의 현재 위치 계산
    public override StepState GetNextState(StepState stepState, StepInput stepInput)
    {
        float timeRatio      = GetTimeRatio(stepState.ElapsedSeconds);
        float moveRatio      = GetMoveRatio(timeRatio);
        Vector2 nextPosition = Vector2.Lerp(stepState.StartPosition, stepState.TargetPosition, moveRatio);

        return stepState.GetMovedState(nextPosition);
    }

    // 시간 비율을 이동 비율로 변환
    protected abstract float GetMoveRatio(float timeRatio);

    // 경과 시간을 시간 비율로 변환
    private float GetTimeRatio(float elapsedSeconds)
    {
        return elapsedSeconds / StepSeconds;
    }

    // 도착점을 월드 좌표로 변환 (영역 밖 비율 허용)
    private Vector2 GetTarget(Rect areaBounds)
    {
        float targetX = Mathf.LerpUnclamped(areaBounds.xMin, areaBounds.xMax, targetRatio.x);
        float targetY = Mathf.LerpUnclamped(areaBounds.yMin, areaBounds.yMax, targetRatio.y);

        return new Vector2(targetX, targetY);
    }
}
