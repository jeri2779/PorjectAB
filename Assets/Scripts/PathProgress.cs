// 적 1마리의 경로 진행 상태 보관
public readonly struct PathProgress
{
    private readonly EnemyPath enemyPath;
    private readonly int stepIndex;
    private readonly StepState stepState;
    private readonly bool hasStarted;
    private readonly bool isFinished;

    public EnemyPath EnemyPath => enemyPath;
    public int StepIndex => stepIndex;
    public StepState StepState => stepState;
    public bool HasStarted => hasStarted;
    public bool IsFinished => isFinished;

    // 시작 위치의 초기 진행 상태 준비
    public PathProgress(EnemyPath enemyPath, StepState firstState)
    {
        this.enemyPath = enemyPath;
        stepIndex      = 0;
        stepState      = firstState;
        hasStarted     = false;
        isFinished     = false;
    }

    // 갱신된 진행 상태 구성
    private PathProgress(EnemyPath enemyPath, int stepIndex, StepState stepState, bool hasStarted, bool isFinished)
    {
        this.enemyPath  = enemyPath;
        this.stepIndex  = stepIndex;
        this.stepState  = stepState;
        this.hasStarted = hasStarted;
        this.isFinished = isFinished;
    }

    // 현재 단계의 갱신된 상태 조회
    public PathProgress GetActiveState(StepState nextState)
    {
        return new PathProgress(enemyPath, stepIndex, nextState, true, false);
    }

    // 다음 단계로 넘어간 새 상태 조회
    public PathProgress GetNextStep(int nextIndex)
    {
        return new PathProgress(enemyPath, nextIndex, stepState, false, false);
    }

    // 마지막 단계가 끝난 새 상태 조회
    public PathProgress GetDoneState()
    {
        return new PathProgress(enemyPath, stepIndex, stepState, true, true);
    }
}
