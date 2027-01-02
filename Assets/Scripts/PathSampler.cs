using UnityEngine;

// 시간을 경로 단계에 배분해 적의 다음 진행 상태 계산
public class PathSampler
{
    // 시작점 비율을 월드 좌표로 변환 (영역 밖 비율 허용)
    public Vector2 GetStartPoint(EnemyPath enemyPath, Rect areaBounds)
    {
        Vector2 startOffset = Vector2.Scale(areaBounds.size, enemyPath.StartRatio);

        return areaBounds.min + startOffset;
    }

    // 주어진 시간만큼 경로를 진행한 새 상태 조회
    public PathProgress SamplePath(PathProgress progress, float frameSeconds, Rect areaBounds, Vector2 playerPosition)
    {
        float restSeconds    = frameSeconds;
        PathProgress current = progress;

        while (ShouldAdvance(restSeconds, current))
        {
            current           = EnsureStarted(current, areaBounds, playerPosition);
            float leftSeconds = GetLeftSeconds(current);
            float moveSeconds = Mathf.Min(restSeconds, leftSeconds);
            bool isStepDone   = restSeconds >= leftSeconds;
            restSeconds      -= moveSeconds;
            current           = MoveStep(current, moveSeconds, areaBounds, playerPosition);
            current           = FinishStep(current, isStepDone);
        }

        return current;
    }

    // 남은 시간이 있고 경로가 끝나지 않았는지 확인
    private bool ShouldAdvance(float restSeconds, PathProgress progress)
    {
        bool hasTime  = restSeconds > 0f;
        bool isActive = !progress.IsFinished;

        return hasTime && isActive;
    }

    // 단계가 시작 전이면 시작 상태를 한 번 계산해 반영
    private PathProgress EnsureStarted(PathProgress progress, Rect areaBounds, Vector2 playerPosition)
    {
        if (progress.HasStarted)
        {
            return progress;
        }

        EnemyPath enemyPath    = progress.EnemyPath;
        PathStep pathStep      = enemyPath.GetStep(progress.StepIndex);
        StepInput startInput   = new StepInput(0f, areaBounds, playerPosition);
        StepState currentState = progress.StepState;
        StepState emptyState   = new StepState(currentState.CurrentPosition);
        StepState startedState = pathStep.GetStartState(emptyState, startInput);

        return progress.GetActiveState(startedState);
    }

    // 현재 단계에 남은 시간 조회
    private float GetLeftSeconds(PathProgress progress)
    {
        EnemyPath enemyPath = progress.EnemyPath;
        PathStep pathStep   = enemyPath.GetStep(progress.StepIndex);
        StepState stepState = progress.StepState;

        return pathStep.StepSeconds - stepState.ElapsedSeconds;
    }

    // 현재 단계의 다음 위치 상태 계산
    private PathProgress MoveStep(PathProgress progress, float moveSeconds, Rect areaBounds, Vector2 playerPosition)
    {
        EnemyPath enemyPath  = progress.EnemyPath;
        PathStep pathStep    = enemyPath.GetStep(progress.StepIndex);
        StepInput stepInput  = new StepInput(moveSeconds, areaBounds, playerPosition);
        StepState stepState  = progress.StepState;
        StepState laterState = stepState.GetLaterState(moveSeconds);
        StepState movedState = pathStep.GetNextState(laterState, stepInput);

        return progress.GetActiveState(movedState);
    }

    // 단계 완료 시 다음 단계 번호 또는 종료 상태로 전환
    private PathProgress FinishStep(PathProgress progress, bool isStepDone)
    {
        if (isStepDone)
        {
            return AdvanceStep(progress);
        }

        return progress;
    }

    // 다음 단계 번호로 전환 (마지막 단계면 종료 상태 반환)
    private PathProgress AdvanceStep(PathProgress progress)
    {
        int nextIndex       = progress.StepIndex + 1;
        EnemyPath enemyPath = progress.EnemyPath;

        if (nextIndex == enemyPath.StepCount)
        {
            return progress.GetDoneState();
        }

        return progress.GetNextStep(nextIndex);
    }
}
