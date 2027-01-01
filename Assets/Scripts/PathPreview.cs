using UnityEngine;

// 테스트 씬에서 적 1마리를 경로 에셋대로 이동 (직전 화면의 플레이어 위치를 읽도록 기체 이동보다 먼저 실행)
[DefaultExecutionOrder(-1)]
public class PathPreview : MonoBehaviour
{
    // 따라갈 경로 에셋
    private EnemyPath enemyPath;

    // 플레이어 방향 단계가 겨눌 기체
    private Transform playerBody;

    private PlayArea playArea;

    private PathStep pathStep;
    private StepState stepState;
    private int stepIndex;
    private float restSeconds;

    // 생성된 적의 경로 미리보기 설정
    public void SetPreview(EnemyPath pathAsset, Transform playerTarget, PlayArea areaSource)
    {
        enemyPath  = pathAsset;
        playerBody = playerTarget;
        playArea   = areaSource;
    }

    // 시작점에서 첫 단계 시작
    private void Start()
    {
        Vector2 startPosition = GetStartPoint();
        stepState = new StepState(startPosition);

        StartStep();
        ShowEnemy();
    }

    // 한 프레임의 이동 순서 호출
    private void Update()
    {
        float deltaTime = Time.deltaTime;

        AdvancePath(deltaTime);
        ShowEnemy();
    }

    // 시작점을 월드 좌표로 변환 (영역 밖 비율 허용)
    private Vector2 GetStartPoint()
    {
        Rect areaBounds     = playArea.Bounds;
        Vector2 startOffset = Vector2.Scale(areaBounds.size, enemyPath.StartRatio);

        return areaBounds.min + startOffset;
    }

    // 지난 시간을 다 쓸 때까지 단계 진행
    private void AdvancePath(float frameSeconds)
    {
        restSeconds = frameSeconds;

        while (restSeconds > 0f)
        {
            RunStep();
        }
    }

    // 현재 단계가 쓸 수 있는 시간만큼 진행
    private void RunStep()
    {
        float leftSeconds = pathStep.StepSeconds - stepState.ElapsedSeconds;
        float moveSeconds = Mathf.Min(restSeconds, leftSeconds);
        bool isFinished   = restSeconds >= leftSeconds;

        restSeconds -= moveSeconds;
        MoveState(moveSeconds);

        if (isFinished)
        {
            ChangeStep();
        }
    }

    // 현재 단계의 다음 상태 반영
    private void MoveState(float moveSeconds)
    {
        StepInput stepInput  = GetInput(moveSeconds);
        StepState laterState = stepState.GetLaterState(moveSeconds);

        stepState = pathStep.GetNextState(laterState, stepInput);
    }

    // 다음 단계로 전환 (마지막 단계가 끝났으면 정지)
    private void ChangeStep()
    {
        stepIndex++;

        if (stepIndex == enemyPath.StepCount)
        {
            StopPath();
            return;
        }

        StartStep();
    }

    // 앞 단계가 실제로 끝난 위치에서 현재 순서의 단계 시작
    private void StartStep()
    {
        StepInput stepInput  = GetInput(0f);
        StepState emptyState = new StepState(stepState.CurrentPosition);

        pathStep  = enemyPath.GetStep(stepIndex);
        stepState = pathStep.GetStartState(emptyState, stepInput);
    }

    // 마지막 위치에서 이동 정지
    private void StopPath()
    {
        restSeconds = 0f;
        enabled     = false;
    }

    // 단계에 전달할 입력 조회
    private StepInput GetInput(float moveSeconds)
    {
        return new StepInput(moveSeconds, playArea.Bounds, playerBody.position);
    }

    // 계산된 위치를 적에 반영
    private void ShowEnemy()
    {
        transform.position = stepState.CurrentPosition;
    }
}
